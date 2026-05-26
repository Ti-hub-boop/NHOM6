# CẤU TRÚC VÀ CHÚ THÍCH CODE

## 1. Cấu trúc dự án

Dự án được xây dựng theo mô hình ASP.NET Core MVC:

- `Models`: chứa các lớp dữ liệu chính. Người phụ trách: Đức Anh.
- `ViewModels`: chứa lớp trung gian truyền dữ liệu cho giao diện. Người phụ trách: Đức Anh.
- `Data`: chứa `ApplicationDbContext` và dữ liệu mẫu. Người phụ trách: Đức Anh.
- `Migrations`: chứa lịch sử thay đổi cơ sở dữ liệu. Người phụ trách: Đức Anh.
- `Controllers`: nhận request, xử lý logic và trả về View. Người phụ trách: Việt Anh.
- `Views`: chứa giao diện Razor `.cshtml`. Người phụ trách: Kiên.
- `wwwroot`: chứa tài nguyên giao diện như CSS, JS, hình ảnh. Người phụ trách: Kiên.
- `Program.cs`, `appsettings.json`: cấu hình chạy ứng dụng và kết nối database. Người phụ trách: Việt Anh.

## 2. Quy tắc chú thích

Mỗi file được chú thích theo kiểu header mô tả:

```csharp
/*
 * File: Tên file
 * Chức năng: Mô tả nhiệm vụ của file
 * Người phụ trách / Owner: Tên thành viên
 */
```

Mỗi class hoặc action chính có chú thích:

- Mục đích sử dụng.
- Dữ liệu đầu vào nếu có.
- Kết quả trả về.
- Người làm đúng theo phần được phân công.

## 3. Nguyên tắc tránh lỗi Razor

Trong file `.cshtml`, dòng `@model` luôn đặt ở đầu file nếu file có khai báo model. Chú thích được đặt phía sau `@model` để tránh lỗi:

```cshtml
@model Product

@*
   File: Details.cshtml
   Chức năng: Hiển thị chi tiết sản phẩm
   Người phụ trách / Owner: Kiên
*@
```
