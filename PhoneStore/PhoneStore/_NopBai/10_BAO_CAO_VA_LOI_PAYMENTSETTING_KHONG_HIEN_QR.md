# Báo cáo vá lỗi: Admin cấu hình thanh toán nhưng trang khách không hiện QR

## Lỗi phát hiện
Admin đã có trang cấu hình thanh toán nhưng trang Checkout của khách vẫn hiện trạng thái “Chưa cấu hình” hoặc “Admin chưa upload ảnh QR”.

## Nguyên nhân kỹ thuật
Bảng `PaymentSettings` có thể có nhiều bản ghi rỗng/cũ do các bản vá trước tự tạo cấu hình khi admin mở trang. Một số action đọc bằng `FirstOrDefault()` nên có thể lấy nhầm bản ghi rỗng thay vì bản ghi admin đã cập nhật.

## Cách vá
- Không dùng `FirstOrDefault()` trực tiếp cho `PaymentSettings` nữa.
- Tạo hàm lấy bản ghi cấu hình đang hoạt động, ưu tiên bản ghi có dữ liệu thật và `UpdatedAt` mới nhất.
- Khi admin mở/lưu cấu hình, hệ thống dọn các bản ghi thừa để chỉ còn một nguồn dữ liệu thanh toán.
- Trang Checkout và OrderSuccess đều đọc cùng một nguồn cấu hình.
- Thêm `validation-summary` ở trang admin để nếu upload file lỗi thì admin thấy thông báo ngay.

## File đã sửa
- `Controllers/AdminController.cs`
- `Controllers/CartController.cs`
- `Views/Admin/PaymentSettings.cshtml`
- `Migrations/20260512030000_FixPaymentSettingsSingleton.cs`

## Cách test
1. Vào `/Admin/PaymentSettings`.
2. Nhập ngân hàng, số tài khoản, chủ tài khoản, số MoMo, tên MoMo.
3. Upload QR ngân hàng và QR MoMo.
4. Bấm “Lưu cấu hình thanh toán”.
5. Quay lại `/Cart/Checkout`.
6. Chọn “Chuyển khoản ngân hàng” hoặc “Ví MoMo”.
7. Kết quả đúng: thông tin và QR đã upload phải hiển thị ở trang khách hàng.
