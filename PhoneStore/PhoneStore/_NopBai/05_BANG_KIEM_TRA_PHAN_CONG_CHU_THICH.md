# BẢNG KIỂM TRA PHÂN CÔNG VÀ CHÚ THÍCH

## Quy tắc đã rà soát

| Nhóm file | Người phụ trách đúng | Ghi chú |
|---|---|---|
| `Controllers/*` | Việt Anh | Xử lý request, logic nghiệp vụ, điều hướng View |
| `Program.cs`, `appsettings.json`, `Security/*`, `Extensions/*` | Việt Anh | Cấu hình hệ thống, bảo mật, tiện ích dùng chung |
| `Views/*` | Kiên | Giao diện Razor, layout, form, bảng dữ liệu |
| `wwwroot/*` | Kiên | CSS, JS, tài nguyên giao diện |
| `Models/*` | Đức Anh | Entity dữ liệu |
| `ViewModels/*` | Đức Anh | Lớp trung gian truyền dữ liệu cho View |
| `Data/*` | Đức Anh | DbContext và dữ liệu mẫu |
| `Migrations/*` | Đức Anh | Lịch sử tạo/cập nhật database |

## Kết quả rà soát

- Đã sửa lại các View không còn ghi nhầm người phụ trách là Việt Anh.
- Đã sửa các Controller về đúng người phụ trách là Việt Anh.
- Đã sửa Models, ViewModels, Data, Migrations về đúng người phụ trách là Đức Anh.
- Đã giữ nguyên quy tắc Razor: nếu file `.cshtml` có `@model` thì `@model` nằm ở dòng đầu tiên.

## Cách giải thích khi báo cáo

Việt Anh là nhóm trưởng, phụ trách logic và tích hợp tổng thể. Kiên phụ trách giao diện nên các file trong `Views` ghi Kiên. Đức Anh phụ trách dữ liệu nên các file trong `Models`, `ViewModels`, `Data`, `Migrations` ghi Đức Anh.
