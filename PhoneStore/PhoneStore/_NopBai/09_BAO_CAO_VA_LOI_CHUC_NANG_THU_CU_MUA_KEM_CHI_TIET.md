# 09. Báo cáo vá lỗi chức năng Thu cũ lên đời, Mua kèm phụ kiện và Chi tiết sản phẩm

## 1. Lỗi tester phát hiện

### Lỗi 1: Banner “Thu cũ lên đời” chỉ là giao diện, chưa có chức năng
- Trước khi vá: Banner ở trang chủ dẫn về danh sách sản phẩm, không có trang nhập thông tin máy cũ.
- Hậu quả: Người dùng bấm vào nhưng không thực hiện được nghiệp vụ thu cũ đổi mới.

### Lỗi 2: Banner “Mua kèm phụ kiện” chưa có hành động thực tế
- Trước khi vá: Banner chỉ điều hướng chung, trang chi tiết sản phẩm không có phần chọn phụ kiện mua kèm.
- Hậu quả: Chức năng mua kèm không tạo ra giá trị trong giỏ hàng.

### Lỗi 3: Trang chi tiết sản phẩm còn đơn giản
- Trước khi vá: Trang chi tiết chưa thể hiện rõ các phần thường có ở trang thương mại điện tử như ảnh lớn, phiên bản, màu sắc, khuyến mãi, thông số kỹ thuật, mua kèm, thu cũ đổi mới.
- Hậu quả: Khó demo luồng bán hàng hoàn chỉnh.

### Lỗi 4: Giỏ hàng và thanh toán cần tách vai trò rõ hơn
- Trước khi vá: Người dùng dễ hiểu nhầm giỏ hàng là nơi thanh toán.
- Sau khi vá: Trang giỏ hàng chỉ kiểm tra sản phẩm/số lượng, trang Checkout là trang thanh toán riêng.

## 2. Những file đã sửa/thêm

| File | Nội dung |
|---|---|
| `Models/TradeInRequest.cs` | Thêm model lưu phiếu thu cũ lên đời |
| `ViewModels/TradeInViewModel.cs` | Thêm ViewModel cho form thu cũ |
| `Controllers/TradeInController.cs` | Thêm GET/POST thu cũ, tính giá dự kiến, lưu phiếu |
| `Views/TradeIn/Index.cshtml` | Giao diện nhập thông tin máy cũ |
| `Views/TradeIn/Result.cshtml` | Giao diện kết quả sau khi gửi phiếu |
| `Data/ApplicationDbContext.cs` | Thêm `DbSet<TradeInRequest>` và cấu hình decimal/index |
| `Migrations/20260512020000_AddTradeInRequests.cs` | Migration tạo bảng `TradeInRequests` |
| `Controllers/HomeController.cs` | Nạp danh sách phụ kiện sang trang chi tiết sản phẩm |
| `Views/Home/Details.cshtml` | Redesign chi tiết sản phẩm, thêm mua kèm phụ kiện và thu cũ |
| `Controllers/CartController.cs` | Thêm action `AddBundle` để thêm sản phẩm chính + phụ kiện vào giỏ |
| `Views/Home/Index.cshtml` | Sửa banner thu cũ/mua kèm thành link có chức năng |
| `Views/Cart/Index.cshtml` | Thêm thông báo tách rõ giỏ hàng và thanh toán |
| `Views/Admin/TradeInList.cshtml` | Admin xem và cập nhật trạng thái phiếu thu cũ |
| `Controllers/AdminController.cs` | Thêm action quản lý phiếu thu cũ |
| `Views/Shared/_AdminLayout.cshtml` | Thêm menu admin “Thu cũ lên đời” |
| `Views/Shared/_Layout.cshtml` | Thêm link “Thu cũ lên đời” và “Phụ kiện” ở menu người dùng |
| `wwwroot/css/site.css` | Thêm CSS cho trang chi tiết, thu cũ, mua kèm |

## 3. Luồng kiểm thử sau khi vá

### TC01 - Thu cũ lên đời từ trang chủ
1. Vào trang chủ.
2. Bấm banner “Thu cũ lên đời”.
3. Nhập thông tin khách và máy cũ.
4. Bấm gửi yêu cầu.
5. Kết quả mong đợi: hệ thống tạo mã phiếu và hiện giá thu dự kiến.

### TC02 - Thu cũ lên đời từ trang chi tiết sản phẩm
1. Vào chi tiết một sản phẩm.
2. Bấm “Thu cũ đổi mới - trợ giá lên đời máy này”.
3. Form thu cũ hiển thị tên máy muốn lên đời.
4. Gửi phiếu.
5. Kết quả mong đợi: phiếu lưu được máy muốn lên đời.

### TC03 - Admin xem phiếu thu cũ
1. Đăng nhập admin.
2. Vào Admin → Thu cũ lên đời.
3. Kiểm tra phiếu vừa gửi.
4. Đổi trạng thái sang Contacted/Approved/Completed.
5. Kết quả mong đợi: trạng thái cập nhật thành công.

### TC04 - Mua kèm phụ kiện
1. Vào trang chi tiết sản phẩm.
2. Cuộn đến phần “Mua kèm phụ kiện giá tốt”.
3. Tick chọn một hoặc nhiều phụ kiện.
4. Bấm thêm combo vào giỏ.
5. Kết quả mong đợi: giỏ hàng có sản phẩm chính và phụ kiện đã chọn.

### TC05 - Giao diện chi tiết sản phẩm
1. Vào trang chi tiết sản phẩm.
2. Kiểm tra các khối: ảnh lớn, ảnh nhỏ, giá, khuyến mãi, thông số, đặc điểm nổi bật, mua kèm, thu cũ, bài viết đánh giá.
3. Kết quả mong đợi: Trang chi tiết hiển thị đủ nội dung như một trang bán hàng hoàn chỉnh.

