# BÁO CÁO VÁ LỖI CHỨC NĂNG THANH TOÁN QR NGÂN HÀNG / MOMO

## 1. Lỗi tester phát hiện

Ở trang admin, quản trị viên có thể cấu hình thông tin thanh toán và upload ảnh QR ngân hàng / QR MoMo trong chức năng `Admin/PaymentSettings`.

Tuy nhiên, khi khách hàng vào trang thanh toán và chọn:

- Chuyển khoản ngân hàng
- Ví MoMo

thì giao diện người dùng chỉ đổi radio phương thức thanh toán, không hiển thị mã QR, không hiển thị số tài khoản, không hiển thị số MoMo và cũng không có hướng dẫn thanh toán cụ thể.

## 2. Nguyên nhân kỹ thuật

Nguyên nhân không nằm ở chức năng upload QR bên admin. Admin vẫn lưu được dữ liệu vào bảng `PaymentSettings`.

Lỗi chính nằm ở luồng khách hàng:

- `CartController.Checkout()` chưa đọc bảng `PaymentSettings`.
- `CheckoutViewModel` chưa có thuộc tính chứa thông tin ngân hàng, MoMo và ảnh QR.
- `Views/Cart/Checkout.cshtml` chỉ có các radio chọn phương thức thanh toán, chưa có panel hiển thị QR tương ứng.
- `OrderSuccess` chưa truyền lại cấu hình thanh toán để khách quét mã sau khi có mã đơn hàng.
- `VNPay` xuất hiện trên giao diện nhưng trong source chưa có cổng thanh toán thật, nên đã khóa lựa chọn này để tránh hiểu nhầm là đã tích hợp.

## 3. Các file đã vá

| File | Nội dung sửa |
|---|---|
| `ViewModels/CartViewModels.cs` | Thêm các thuộc tính nhận dữ liệu thanh toán: ngân hàng, số tài khoản, chủ tài khoản, QR ngân hàng, số MoMo, tên MoMo, QR MoMo, tiền tố nội dung chuyển khoản. |
| `Controllers/CartController.cs` | Thêm hàm `HydrateCheckoutPaymentSettings()` để đọc bảng `PaymentSettings` và gán dữ liệu sang `CheckoutViewModel`. |
| `Controllers/CartController.cs` | Gọi `HydrateCheckoutPaymentSettings(model)` ở cả GET Checkout và khi POST Checkout bị lỗi validate để giao diện không mất QR. |
| `Controllers/CartController.cs` | Truyền `ViewBag.PaymentSetting` sang `OrderSuccess` để trang đặt hàng thành công hiển thị QR và nội dung thanh toán theo mã đơn. |
| `Views/Cart/Checkout.cshtml` | Thêm panel hiển thị hướng dẫn thanh toán tương ứng khi khách chọn COD, ngân hàng hoặc MoMo. |
| `Views/Cart/Checkout.cshtml` | Thêm JavaScript bật/tắt panel QR theo radio đang chọn. |
| `Views/Cart/Checkout.cshtml` | Khóa lựa chọn VNPay vì source chưa tích hợp cổng VNPay thật. |
| `Views/Cart/OrderSuccess.cshtml` | Hiển thị lại QR ngân hàng hoặc QR MoMo sau khi đơn hàng được tạo, kèm nội dung thanh toán chính xác theo mã đơn. |
| `wwwroot/css/site.css` | Thêm CSS cho thẻ thanh toán được chọn, panel QR, ảnh QR, thông tin tài khoản và khối thanh toán ở trang thành công. |

## 4. Luồng hoạt động sau khi vá

### 4.1. Admin cấu hình thanh toán

1. Admin vào `Admin/PaymentSettings`.
2. Nhập thông tin ngân hàng, số tài khoản, chủ tài khoản.
3. Upload ảnh QR ngân hàng.
4. Nhập số điện thoại MoMo, tên tài khoản MoMo.
5. Upload ảnh QR MoMo.
6. Bấm lưu.
7. Dữ liệu được lưu vào bảng `PaymentSettings`.

### 4.2. Khách hàng thanh toán

1. Khách vào giỏ hàng và bấm thanh toán.
2. `CartController.Checkout()` đọc giỏ hàng trong Session.
3. Controller đọc bảng `PaymentSettings`.
4. Controller gán thông tin thanh toán vào `CheckoutViewModel`.
5. View hiển thị các phương thức thanh toán.
6. Nếu khách chọn ngân hàng, panel QR ngân hàng hiện ra.
7. Nếu khách chọn MoMo, panel QR MoMo hiện ra.
8. Sau khi đặt hàng thành công, trang `OrderSuccess` hiển thị lại QR và nội dung thanh toán dạng: `THANHTOAN ORD...`.

## 5. Test case sau khi vá

| Mã test | Bước kiểm tra | Kết quả mong đợi |
|---|---|---|
| PAY-01 | Admin upload QR ngân hàng, lưu cấu hình | Trang admin hiển thị QR ngân hàng hiện tại |
| PAY-02 | Admin upload QR MoMo, lưu cấu hình | Trang admin hiển thị QR MoMo hiện tại |
| PAY-03 | Khách vào trang Checkout, chọn Chuyển khoản ngân hàng | Hiện QR ngân hàng, tên ngân hàng, số tài khoản, chủ tài khoản |
| PAY-04 | Khách chọn Ví MoMo | Hiện QR MoMo, số MoMo, tên tài khoản MoMo |
| PAY-05 | Khách chọn COD | Hiện hướng dẫn thanh toán khi nhận hàng |
| PAY-06 | Khách đặt đơn bằng BankTransfer | Trang thành công hiển thị QR ngân hàng và nội dung chuyển khoản theo mã đơn |
| PAY-07 | Khách đặt đơn bằng MoMo | Trang thành công hiển thị QR MoMo và nội dung thanh toán theo mã đơn |
| PAY-08 | Khách cố gửi PaymentMethod = VNPay bằng request giả | Controller báo phương thức thanh toán không hợp lệ |

## 6. Ghi chú trình bày với giảng viên

Lỗi cũ là lỗi thiếu liên kết dữ liệu giữa khu vực admin và khu vực khách hàng. Admin có lưu được QR, nhưng trang checkout không đọc bảng cấu hình thanh toán nên khách không thể nhìn thấy QR.

Sau khi vá, chức năng thanh toán đã đi đủ luồng MVC:

- Model: `PaymentSetting` lưu cấu hình thanh toán.
- ViewModel: `CheckoutViewModel` nhận dữ liệu để hiển thị ra giao diện khách.
- Controller: `CartController` đọc dữ liệu từ database và truyền sang View.
- View: `Checkout.cshtml` và `OrderSuccess.cshtml` hiển thị QR và hướng dẫn thanh toán cho khách.
