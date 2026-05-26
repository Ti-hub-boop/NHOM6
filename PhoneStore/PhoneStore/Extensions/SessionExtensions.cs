/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Extensions/SessionExtensions.cs
 * Tầng xử lý     : Extension - hàm mở rộng hỗ trợ hệ thống
 * Người phụ trách: Việt Anh
 * Chức năng      : File này phục vụ chức năng SessionExtensions trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using System.Text.Json;

namespace PhoneStore.Extensions
{
    public static class SessionExtensions
    {
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T? GetObject<T>(this ISession session, string key)
        {
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var json = session.GetString(key);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (string.IsNullOrWhiteSpace(json))
            {
                // Dòng dưới trả kết quả về nơi gọi hàm/action.
                return default;
            }

            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
