# BÁO CÁO TESTER - CÁC LỖI ĐÃ VÁ

## 1. Lỗi bảo mật mật khẩu
- File sửa: `Security/PasswordHelper.cs`
- Lỗi cũ: dùng SHA256 thường, không có salt.
- Đã vá: chuyển sang PBKDF2-HMAC-SHA256, có salt ngẫu nhiên, có số vòng lặp, so sánh bằng FixedTimeEquals.
- Có hỗ trợ dữ liệu cũ: tài khoản cũ dùng SHA256 vẫn đăng nhập được và sẽ được nâng cấp hash sau khi đăng nhập đúng.

## 2. Lỗi tài khoản admin demo hardcode yếu
- File sửa: `Data/DbSeeder.cs`
- Lỗi cũ: mật khẩu admin demo quá dễ đoán.
- Đã vá: hỗ trợ lấy admin từ biến môi trường `PHONESTORE_ADMIN_EMAIL`, `PHONESTORE_ADMIN_PASSWORD`.
- Mặc định demo mới: `admin@phonestore.local / Admin@PhoneStore2026!`.

## 3. Lỗi đặt hàng vượt tồn kho
- File sửa: `Controllers/CartController.cs`
- Lỗi cũ: kiểm tra tồn kho trước rồi mới lưu, dễ bị lỗi khi nhiều người cùng đặt.
- Đã vá: dùng transaction `Serializable`, kiểm tra tồn kho ngay trong transaction rồi mới trừ kho và tạo đơn.

## 4. Lỗi lộ thông tin đơn hàng
- File sửa: `Controllers/CartController.cs`
- Lỗi cũ: ai biết mã đơn đều có thể xem đơn hàng.
- Đã vá: người đăng nhập chỉ xem đơn của chính mình; khách vãng lai chỉ xem được đơn vừa đặt trong Session hiện tại.

## 5. Lỗi upload ảnh giả mạo
- File sửa: `Controllers/AdminController.cs`
- Lỗi cũ: chỉ kiểm tra đuôi file.
- Đã vá: kiểm tra đuôi file, MIME type và chữ ký file thật của jpg/png/gif/webp.

## 6. Lỗi xóa file thiếu giới hạn thư mục
- File sửa: `Controllers/AdminController.cs`
- Lỗi cũ: đường dẫn xóa file chưa khóa chặt trong `wwwroot/images`.
- Đã vá: chuẩn hóa đường dẫn tuyệt đối và chỉ cho phép xóa file nằm trong `wwwroot/images`.

## 7. Thiếu unique index cho dữ liệu quan trọng
- File sửa: `Data/ApplicationDbContext.cs`
- Migration thêm: `Migrations/20260512010000_AddSecurityIndexes.cs`
- Đã vá: thêm unique index cho `ProductCode`, `Category.Slug`, `BlogPost.Slug`, `OrderCode`.

## 8. Cookie và Session thiếu cấu hình bảo vệ
- File sửa: `Program.cs`
- Đã vá: thêm `HttpOnly`, `SameSite=Lax`, `SecurePolicy` phù hợp development/production.

## Tài khoản demo sau khi vá
- Admin: `admin@phonestore.local`
- Mật khẩu: `Admin@PhoneStore2026!`
- User mẫu: `vana@example.com / 123456`, `thib@example.com / 123456`

## Ghi chú khi chạy
- Nếu dùng database cũ, Seeder sẽ đặt lại mật khẩu admin theo mật khẩu demo mới hoặc theo biến môi trường.
- Khi chạy dự án, `Program.cs` có `context.Database.Migrate()`, nên migration mới sẽ tự áp dụng nếu kết nối database đúng.
