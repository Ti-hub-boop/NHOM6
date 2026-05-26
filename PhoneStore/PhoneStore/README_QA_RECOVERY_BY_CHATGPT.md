# QA Recovery by ChatGPT

Bản này được dựng lại theo hướng ổn định:

- Lấy project gốc làm nền để không mất các chức năng cũ.
- Giữ lại các chức năng cũ: Home, Details, Cart, Checkout, Account, Admin, Blog, Trade-in, PaymentSettings.
- Thêm lại/nâng cấp có kiểm soát: thông số kỹ thuật sản phẩm, lọc thật, phân trang, so sánh, yêu thích.
- Fix nút Chi tiết trên card sản phẩm trang chủ.
- Fix phần chọn màu/bộ nhớ ở chi tiết sản phẩm: tách chuỗi theo dấu phẩy thành từng nút riêng.
- Dùng ảnh fallback `/images/no-image.svg` để tránh vỡ ảnh.
- Migration mới `20260521090000_AddProductAdvancedFeatures.cs` không sửa cột `UserAccounts.Email`, tránh lỗi index `IX_UserAccounts_Email`.

## Chạy trên Visual Studio

1. Mở `PhoneStore.sln`
2. Build Solution
3. Mở Package Manager Console
4. Chạy:

```powershell
Update-Database
```

5. Bấm HTTPS/F5 để chạy web.

Nếu đang dùng database cũ bị migration lỗi từ bản Antigravity, hãy xóa migration lỗi `20260521004546_AddProductTechnicalSpecs.cs` khỏi project trước, hoặc dùng hẳn bản zip này ở thư mục mới.
