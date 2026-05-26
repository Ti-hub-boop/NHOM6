# Hướng dẫn dùng Git & GitHub quản lý phiên bản

## Lần đầu tạo Git
```bash
git init
git add .
git commit -m "Khoi tao du an PhoneStore"
git branch -M main
git remote add origin LINK_REPOSITORY_GITHUB
git push -u origin main
```

## Chia branch cho 3 người
```bash
git checkout -b ui-figma
git checkout -b cart-account
git checkout -b admin-database
```

## Mỗi lần làm xong một phần
```bash
git status
git add .
git commit -m "Mo ta phan vua lam"
git push origin ten-branch
```

## Trước khi nộp bài
```bash
git checkout main
git pull origin main
dotnet ef database update
dotnet run
```

## Gợi ý commit rõ ràng
- `feat: thiet ke lai trang chu theo figma`
- `feat: them chuc nang gio hang`
- `fix: sua loi dang nhap admin`
- `docs: bo sung chu thich code`
