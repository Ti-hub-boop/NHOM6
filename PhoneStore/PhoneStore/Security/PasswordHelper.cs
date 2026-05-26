/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Security/PasswordHelper.cs
 * Tầng xử lý     : Security - hỗ trợ bảo mật
 * Người phụ trách: Việt Anh
 * Chức năng      : Băm mật khẩu, kiểm tra mật khẩu đăng nhập và hỗ trợ nâng cấp hash cũ.
 * Cách hoạt động :
 *   1. Khi đăng ký/tạo tài khoản, mật khẩu gốc được băm bằng PBKDF2 kèm salt ngẫu nhiên.
 *   2. Khi đăng nhập, hệ thống tách salt + số vòng lặp từ hash đã lưu rồi so sánh bằng FixedTimeEquals.
 *   3. Với dữ liệu cũ đang dùng SHA256, hệ thống vẫn cho kiểm tra để tránh làm hỏng tài khoản cũ.
 * Ghi chú        : Không lưu mật khẩu gốc trong database; chỉ lưu chuỗi hash đã được bảo vệ.
 * ========================================================= */

using System.Security.Cryptography;
using System.Text;

namespace PhoneStore.Security
{
    // Lớp static này gom các hàm xử lý mật khẩu để Controller/Seeder gọi dùng chung.
    public static class PasswordHelper
    {
        // Tiền tố giúp nhận biết hash mới đang dùng thuật toán PBKDF2.
        private const string CurrentFormatPrefix = "PBKDF2";

        // Số vòng lặp càng cao thì việc dò mật khẩu càng tốn thời gian hơn.
        private const int IterationCount = 100_000;

        // Salt 16 byte giúp cùng một mật khẩu nhưng mỗi tài khoản có hash khác nhau.
        private const int SaltSizeInBytes = 16;

        // Hash 32 byte tương ứng 256 bit, đủ dùng cho PBKDF2-HMAC-SHA256.
        private const int HashSizeInBytes = 32;

        // Ký tự phân tách các phần trong chuỗi lưu xuống database.
        private const char Separator = '$';

        public static string HashPassword(string password)
        {
            // Nếu nơi gọi truyền null thì chuyển thành chuỗi rỗng để tránh lỗi runtime.
            password ??= string.Empty;

            // Tạo salt ngẫu nhiên cho từng lần băm để chống rainbow table.
            var salt = RandomNumberGenerator.GetBytes(SaltSizeInBytes);

            // Sinh hash bằng PBKDF2-HMAC-SHA256 với số vòng lặp đã cấu hình.
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                IterationCount,
                HashAlgorithmName.SHA256,
                HashSizeInBytes);

            // Ghép thuật toán, số vòng lặp, salt và hash thành một chuỗi để lưu database.
            return string.Join(
                Separator,
                CurrentFormatPrefix,
                IterationCount,
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        public static bool VerifyPassword(string password, string passwordHash)
        {
            // Nếu nơi gọi truyền null thì chuyển thành chuỗi rỗng để tránh lỗi runtime.
            password ??= string.Empty;

            // Nếu hash trong database rỗng thì chắc chắn không cho đăng nhập.
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                return false;
            }

            // Nếu là hash PBKDF2 mới thì kiểm tra bằng salt và số vòng lặp đã lưu.
            if (IsCurrentPbkdf2Hash(passwordHash))
            {
                return VerifyCurrentPbkdf2Password(password, passwordHash);
            }

            // Nếu là hash SHA256 cũ thì vẫn kiểm tra để không làm hỏng tài khoản cũ sau khi nâng cấp code.
            if (IsLegacySha256Hash(passwordHash))
            {
                var legacyHash = HashPasswordLegacySha256(password);
                return string.Equals(legacyHash, passwordHash, StringComparison.OrdinalIgnoreCase);
            }

            // Nếu chuỗi hash không thuộc định dạng nào đã biết thì từ chối đăng nhập.
            return false;
        }

        public static bool NeedsRehash(string passwordHash)
        {
            // Hash cần nâng cấp nếu chưa phải định dạng PBKDF2 hiện tại.
            return !IsCurrentPbkdf2Hash(passwordHash);
        }

        private static bool VerifyCurrentPbkdf2Password(string password, string passwordHash)
        {
            try
            {
                // Tách chuỗi hash theo định dạng: PBKDF2$số_vòng_lặp$salt_base64$hash_base64.
                var parts = passwordHash.Split(Separator);

                // Hash hợp lệ phải có đúng 4 phần.
                if (parts.Length != 4)
                {
                    return false;
                }

                // Phần đầu tiên phải là tiền tố thuật toán hiện tại.
                if (!string.Equals(parts[0], CurrentFormatPrefix, StringComparison.Ordinal))
                {
                    return false;
                }

                // Chuyển số vòng lặp từ chuỗi sang int.
                if (!int.TryParse(parts[1], out var iterations) || iterations <= 0)
                {
                    return false;
                }

                // Giải mã salt từ Base64.
                var salt = Convert.FromBase64String(parts[2]);

                // Giải mã hash đã lưu từ Base64.
                var storedHash = Convert.FromBase64String(parts[3]);

                // Băm lại mật khẩu người dùng nhập với đúng salt và số vòng lặp đã lưu.
                var inputHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    storedHash.Length);

                // So sánh theo thời gian cố định để giảm nguy cơ timing attack.
                return CryptographicOperations.FixedTimeEquals(inputHash, storedHash);
            }
            catch
            {
                // Nếu chuỗi hash bị sai định dạng Base64 hoặc lỗi parse thì từ chối đăng nhập.
                return false;
            }
        }

        private static bool IsCurrentPbkdf2Hash(string value)
        {
            // Hash PBKDF2 mới luôn bắt đầu bằng tiền tố PBKDF2$.
            return value.StartsWith(CurrentFormatPrefix + Separator, StringComparison.Ordinal);
        }

        private static bool IsLegacySha256Hash(string value)
        {
            // Hash SHA256 cũ có 64 ký tự hệ 16.
            return value.Length == 64 && value.All(c => Uri.IsHexDigit(c));
        }

        private static string HashPasswordLegacySha256(string password)
        {
            // Hàm này chỉ dùng để kiểm tra dữ liệu cũ, không dùng cho tài khoản mới.
            using var sha256 = SHA256.Create();

            // Chuyển mật khẩu thành mảng byte UTF-8 trước khi băm.
            var bytes = Encoding.UTF8.GetBytes(password);

            // Tạo hash SHA256 theo cách cũ để so khớp với database cũ.
            var hash = sha256.ComputeHash(bytes);

            // Chuyển hash sang chuỗi hex giống định dạng cũ.
            return Convert.ToHexString(hash);
        }
    }
}
