# Hướng dẫn chạy dự án

Mở terminal tại thư mục chứa file `PhoneStore.csproj`, sau đó chạy:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

Nếu lỗi database cũ, có thể xóa database `PhoneStoreDb` trong SQL Server Object Explorer rồi chạy lại:

```bash
dotnet ef database update
dotnet run
```

Sau khi chạy, mở link hiện trong terminal, thường là `https://localhost:xxxx` hoặc `http://localhost:xxxx`.
