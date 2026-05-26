# PHÂN CÔNG NHIỆM VỤ CODE - NHÓM 3 NGƯỜI

## Nguyên tắc phân công

Nhóm phân công theo đúng cấu trúc MVC để tránh trùng lặp và dễ kiểm tra:

| Thành viên | Vai trò | Phần phụ trách chính | Vị trí file/thư mục |
|---|---|---|---|
| Việt Anh | Nhóm trưởng / xử lý logic | Cấu hình dự án, Controller, luồng xử lý nghiệp vụ, kiểm tra và tích hợp code | `Program.cs`, `appsettings.json`, `Controllers/*`, `Security/*`, `Extensions/*` |
| Kiên | Giao diện / View | Thiết kế và chỉnh sửa giao diện Razor, layout, form, bảng hiển thị, CSS/JS giao diện | `Views/*`, `wwwroot/*` |
| Đức Anh | Dữ liệu / Model | Xây dựng Model, ViewModel, DbContext, Migration, cấu trúc dữ liệu | `Models/*`, `ViewModels/*`, `Data/*`, `Migrations/*` |

## Chi tiết công việc của Việt Anh

- Quản lý tiến độ và phân chia công việc cho nhóm.
- Cấu hình chương trình chạy qua `Program.cs`.
- Cấu hình kết nối cơ sở dữ liệu trong `appsettings.json`.
- Xử lý các Controller: `AccountController`, `AdminController`, `BlogController`, `CartController`, `HomeController`.
- Kiểm tra luồng xử lý CRUD, đăng nhập/đăng ký, giỏ hàng, đơn hàng, quản trị.
- Rà soát lỗi build, lỗi Razor và lỗi logic trước khi nộp.

## Chi tiết công việc của Kiên

- Xây dựng các file giao diện trong thư mục `Views`.
- Làm layout chung, giao diện trang chủ, đăng nhập, đăng ký, giỏ hàng, thanh toán, blog và admin view.
- Hiển thị dữ liệu từ Controller truyền sang View bằng Razor.
- Chỉnh form, bảng dữ liệu, nút thao tác và bố cục giao diện.

## Chi tiết công việc của Đức Anh

- Xây dựng các entity trong thư mục `Models`.
- Xây dựng các ViewModel trong thư mục `ViewModels`.
- Cấu hình `ApplicationDbContext`.
- Quản lý migration trong thư mục `Migrations`.
- Hỗ trợ tạo dữ liệu mẫu qua `DbSeeder`.

## Lưu ý khi kiểm tra chú thích trong code

- File trong `Controllers` ghi người phụ trách là **Việt Anh**.
- File trong `Views` ghi người phụ trách là **Kiên**.
- File trong `Models`, `ViewModels`, `Data`, `Migrations` ghi người phụ trách là **Đức Anh**.
- Các file cấu hình hệ thống ghi người phụ trách là **Việt Anh** vì Việt Anh là nhóm trưởng kiểm soát tích hợp.
