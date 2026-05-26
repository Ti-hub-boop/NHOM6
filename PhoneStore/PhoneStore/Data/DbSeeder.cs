/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Data/DbSeeder.cs
 * Tầng xử lý     : Data - kết nối database và cấu hình quan hệ
 * Người phụ trách: Đức Anh
 * Chức năng      : File này tạo dữ liệu mẫu ban đầu để demo chức năng.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using PhoneStore.Models;
using PhoneStore.Security;

namespace PhoneStore.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!context.Categories.Any())
            {
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var phoneCategory = new Category
                {
                    Name = "Điện thoại",
                    Slug = "dien-thoai"
                };

                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var accessoryCategory = new Category
                {
                    Name = "Phụ kiện",
                    Slug = "phu-kien"
                };

                context.Categories.AddRange(phoneCategory, accessoryCategory);
                // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
                context.SaveChanges();
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!context.Products.Any())
            {
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var phoneCategory = context.Categories.First(c => c.Slug == "dien-thoai");
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var accessoryCategory = context.Categories.First(c => c.Slug == "phu-kien");

                context.Products.AddRange(
                    new Product
                    {
                        ProductCode = "IP15-APL",
                        Name = "iPhone 15",
                        Brand = "Apple",
                        Price = 22990000,
                        Stock = 10,
                        Description = "Điện thoại Apple iPhone 15",
                        ImageUrl = "/images/no-image.svg",
                        CategoryId = phoneCategory.Id,
                        OriginalPrice = 24990000,
                        Ram = "6GB",
                        Storage = "128GB",
                        Color = "Đen",
                        Screen = "6.1 inch Super Retina XDR",
                        Camera = "Camera chính 48MP",
                        Battery = "Pin dùng cả ngày, sạc nhanh",
                        Chip = "Apple A16 Bionic",
                        OperatingSystem = "iOS",
                        IsFeatured = true,
                        IsFlashSale = true,
                        CreatedAt = DateTime.Now.AddDays(-20),
                        UpdatedAt = DateTime.Now
                    },
                    new Product
                    {
                        ProductCode = "S24-SAM",
                        Name = "Samsung Galaxy S24",
                        Brand = "Samsung",
                        Price = 20990000,
                        Stock = 8,
                        Description = "Điện thoại Samsung Galaxy S24",
                        ImageUrl = "/images/no-image.svg",
                        CategoryId = phoneCategory.Id,
                        OriginalPrice = 22990000,
                        Ram = "8GB",
                        Storage = "256GB",
                        Color = "Tím",
                        Screen = "6.2 inch Dynamic AMOLED 2X",
                        Camera = "Camera 50MP, zoom quang học",
                        Battery = "4000mAh, sạc nhanh",
                        Chip = "Exynos 2400 / Snapdragon",
                        OperatingSystem = "Android",
                        IsFeatured = true,
                        IsFlashSale = true,
                        CreatedAt = DateTime.Now.AddDays(-18),
                        UpdatedAt = DateTime.Now
                    },
                    new Product
                    {
                        ProductCode = "APP2-APL",
                        Name = "AirPods Pro 2",
                        Brand = "Apple",
                        Price = 5990000,
                        Stock = 15,
                        Description = "Tai nghe không dây AirPods Pro 2",
                        ImageUrl = "/images/no-image.svg",
                        CategoryId = accessoryCategory.Id,
                        OriginalPrice = 6990000,
                        Color = "Trắng",
                        Battery = "Hộp sạc USB-C",
                        IsFeatured = true,
                        CreatedAt = DateTime.Now.AddDays(-12),
                        UpdatedAt = DateTime.Now
                    },
                    new Product
                    {
                        ProductCode = "SAC20-APL",
                        Name = "Sạc nhanh 20W",
                        Brand = "Apple",
                        Price = 590000,
                        Stock = 20,
                        Description = "Củ sạc nhanh 20W",
                        ImageUrl = "/images/no-image.svg",
                        CategoryId = accessoryCategory.Id,
                        OriginalPrice = 790000,
                        Color = "Trắng",
                        Battery = "Sạc nhanh 20W",
                        CreatedAt = DateTime.Now.AddDays(-10),
                        UpdatedAt = DateTime.Now
                    }
                );

                // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
                context.SaveChanges();
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var productsWithoutCode = context.Products
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Where(p => string.IsNullOrWhiteSpace(p.ProductCode))
                .ToList();

            // Dòng dưới lặp qua danh sách để xử lý từng phần tử.
            foreach (var product in productsWithoutCode)
            {
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                product.ProductCode = $"SP{product.Id:D4}";
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (productsWithoutCode.Any())
            {
                // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
                context.SaveChanges();
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!context.UserAccounts.Any())
            {
                context.UserAccounts.AddRange(
                    new UserAccount
                    {
                        FullName = "Nguyễn Văn A",
                        Email = "vana@example.com",
                        // Dòng dưới xử lý mật khẩu bằng cơ chế bảo mật.
                        PasswordHash = PasswordHelper.HashPassword("123456"),
                        PhoneNumber = "0901234567",
                        Address = "123 Lê Lợi, Quận 1, TP.HCM",
                        Role = "User",
                        IsActive = true,
                        CreatedAt = DateTime.Now.AddDays(-10)
                    },
                    new UserAccount
                    {
                        FullName = "Trần Thị B",
                        Email = "thib@example.com",
                        // Dòng dưới xử lý mật khẩu bằng cơ chế bảo mật.
                        PasswordHash = PasswordHelper.HashPassword("123456"),
                        PhoneNumber = "0912345678",
                        Address = "45 Trần Hưng Đạo, Đà Nẵng",
                        Role = "User",
                        IsActive = true,
                        CreatedAt = DateTime.Now.AddDays(-7)
                    }
                );

                // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
                context.SaveChanges();
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var existingUsers = context.UserAccounts.ToList();
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var hasUserUpdates = false;

            // Dòng dưới lặp qua danh sách để xử lý từng phần tử.
            foreach (var user in existingUsers)
            {
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var normalizedEmail = NormalizeEmail(user.Email);
                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (user.Email != normalizedEmail)
                {
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    user.Email = normalizedEmail;
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    hasUserUpdates = true;
                }

                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (string.IsNullOrWhiteSpace(user.PasswordHash))
                {
                    // Dòng dưới xử lý mật khẩu bằng cơ chế bảo mật.
                    user.PasswordHash = PasswordHelper.HashPassword("123456");
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    hasUserUpdates = true;
                }

                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (string.IsNullOrWhiteSpace(user.Role))
                {
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    user.Role = "User";
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    hasUserUpdates = true;
                }
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (hasUserUpdates)
            {
                // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
                context.SaveChanges();
            }

            // Dòng dưới lấy email admin từ biến môi trường; nếu không có thì dùng tài khoản demo local.
            var adminEmail = NormalizeEmail(Environment.GetEnvironmentVariable("PHONESTORE_ADMIN_EMAIL") ?? "admin@phonestore.local");
            // Dòng dưới lấy mật khẩu admin từ biến môi trường; nếu không có thì dùng mật khẩu demo mạnh hơn bản cũ.
            var adminPassword = Environment.GetEnvironmentVariable("PHONESTORE_ADMIN_PASSWORD") ?? "Admin@PhoneStore2026!";
            // Dòng dưới tìm admin hiện có để tránh tạo trùng tài khoản quản trị.
            var adminAccount = context.UserAccounts.FirstOrDefault(x => x.Email == adminEmail);

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (adminAccount == null)
            {
                context.UserAccounts.Add(new UserAccount
                {
                    FullName = "Quản trị viên",
                    Email = adminEmail,
                    // Dòng dưới xử lý mật khẩu bằng PBKDF2 kèm salt thay vì SHA256 thường.
                    PasswordHash = PasswordHelper.HashPassword(adminPassword),
                    PhoneNumber = "0900000000",
                    Address = "Văn phòng PhoneStore",
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                });

                // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
                context.SaveChanges();
            }
            else
            {
                // Dòng dưới đảm bảo tài khoản admin seed luôn có vai trò Admin.
                adminAccount.Role = "Admin";
                // Dòng dưới đảm bảo tài khoản admin seed không bị khóa trong dữ liệu demo.
                adminAccount.IsActive = true;

                // Không reset mật khẩu admin đã tồn tại để tránh mất mật khẩu thật khi app khởi động lại.

                // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
                context.SaveChanges();
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!context.Orders.Any())
            {
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var seededProducts = context.Products.ToList();
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var users = context.UserAccounts.Where(x => x.Role == "User").ToList();

                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var iphone = seededProducts.FirstOrDefault(p => p.Name == "iPhone 15");
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var airpods = seededProducts.FirstOrDefault(p => p.Name == "AirPods Pro 2");
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var samsung = seededProducts.FirstOrDefault(p => p.Name == "Samsung Galaxy S24");

                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var userA = users.FirstOrDefault(u => u.PhoneNumber == "0901234567");
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var userB = users.FirstOrDefault(u => u.PhoneNumber == "0912345678");

                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (iphone != null && airpods != null && samsung != null && userA != null && userB != null)
                {
                    // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                    var order1 = new Order
                    {
                        OrderCode = "ORD20260402001",
                        CustomerName = "Nguyễn Văn A",
                        PhoneNumber = "0901234567",
                        Address = "123 Lê Lợi, Quận 1, TP.HCM",
                        Note = "Giao giờ hành chính",
                        PaymentMethod = "BankTransfer",
                        PaymentStatus = "Paid",
                        Status = "Completed",
                        TotalAmount = iphone.Price + airpods.Price,
                        CreatedAt = DateTime.Now.AddDays(-2),
                        UserAccountId = userA.Id
                    };

                    order1.OrderItems.Add(new OrderItem
                    {
                        ProductId = iphone.Id,
                        ProductCode = iphone.ProductCode,
                        ProductName = iphone.Name,
                        ProductImageUrl = iphone.ImageUrl,
                        Quantity = 1,
                        UnitPrice = iphone.Price
                    });

                    order1.OrderItems.Add(new OrderItem
                    {
                        ProductId = airpods.Id,
                        ProductCode = airpods.ProductCode,
                        ProductName = airpods.Name,
                        ProductImageUrl = airpods.ImageUrl,
                        Quantity = 1,
                        UnitPrice = airpods.Price
                    });

                    // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                    var order2 = new Order
                    {
                        OrderCode = "ORD20260402002",
                        CustomerName = "Trần Thị B",
                        PhoneNumber = "0912345678",
                        Address = "45 Trần Hưng Đạo, Đà Nẵng",
                        Note = "Gọi trước khi giao",
                        PaymentMethod = "MoMo",
                        PaymentStatus = "Paid",
                        Status = "Confirmed",
                        TotalAmount = samsung.Price,
                        CreatedAt = DateTime.Now.AddDays(-1),
                        UserAccountId = userB.Id
                    };

                    order2.OrderItems.Add(new OrderItem
                    {
                        ProductId = samsung.Id,
                        ProductCode = samsung.ProductCode,
                        ProductName = samsung.Name,
                        ProductImageUrl = samsung.ImageUrl,
                        Quantity = 1,
                        UnitPrice = samsung.Price
                    });

                    context.Orders.AddRange(order1, order2);
                    // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
                    context.SaveChanges();
                }
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var allUsers = context.UserAccounts.Where(x => x.Role == "User").ToList();
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var ordersWithoutUser = context.Orders.Where(o => o.UserAccountId == null).ToList();

            // Dòng dưới lặp qua danh sách để xử lý từng phần tử.
            foreach (var order in ordersWithoutUser)
            {
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var matchedUser = allUsers.FirstOrDefault(u =>
                    u.PhoneNumber == order.PhoneNumber ||
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    u.FullName == order.CustomerName);

                // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
                if (matchedUser != null)
                {
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    order.UserAccountId = matchedUser.Id;
                }
            }

            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var allProducts = context.Products.ToList();
            // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
            var orderItemsWithoutCode = context.OrderItems
                // Dòng dưới dùng LINQ để lọc/chọn/sắp xếp/nạp dữ liệu liên quan.
                .Where(oi => string.IsNullOrWhiteSpace(oi.ProductCode))
                .ToList();

            // Dòng dưới lặp qua danh sách để xử lý từng phần tử.
            foreach (var item in orderItemsWithoutCode)
            {
                // Dòng dưới tạo biến trung gian để lưu dữ liệu phục vụ bước xử lý tiếp theo.
                var product = allProducts.FirstOrDefault(p => p.Id == item.ProductId);
                // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                item.ProductCode = product?.ProductCode ?? $"SP{item.ProductId:D4}";
            }

            // Dòng dưới kiểm tra điều kiện để quyết định nhánh xử lý.
            if (!context.BlogPosts.Any())
            {
                context.BlogPosts.AddRange(
                    new BlogPost
                    {
                        Title = "iPhone 15 còn đáng mua trong năm 2026 không?",
                        Slug = "iphone-15-con-dang-mua-trong-nam-2026-khong",
                        Summary = "Đánh giá nhanh hiệu năng, camera, pin và mức giá hiện tại của iPhone 15.",
                        Content = @"iPhone 15 vẫn là một lựa chọn rất mạnh trong năm 2026.

Máy có hiệu năng ổn định, camera tốt, pin đủ dùng cho nhu cầu phổ thông và hệ sinh thái Apple vẫn là điểm cộng lớn.

Nếu người dùng cần một chiếc iPhone cân bằng giữa giá và trải nghiệm, đây vẫn là dòng rất đáng cân nhắc.",
                        ThumbnailUrl = "/images/no-image.svg",
                        IsPublished = true,
                        PublishedAt = DateTime.Now.AddDays(-3),
                        CreatedAt = DateTime.Now.AddDays(-3),
                        UpdatedAt = DateTime.Now.AddDays(-3)
                    },
                    new BlogPost
                    {
                        Title = "5 tiêu chí chọn điện thoại chơi game tầm trung",
                        Slug = "5-tieu-chi-chon-dien-thoai-choi-game-tam-trung",
                        Summary = "Những điểm cần kiểm tra trước khi mua điện thoại gaming tầm trung.",
                        Content = @"Khi chọn điện thoại chơi game tầm trung, nên ưu tiên 5 yếu tố chính:

1. Chipset đủ mạnh và ổn định nhiệt.
2. Màn hình tần số quét cao.
3. Pin lớn và sạc nhanh.
4. RAM đủ dùng cho đa nhiệm.
5. Hệ thống tản nhiệt và phần mềm tối ưu.

Không nên chỉ nhìn vào dung lượng RAM hoặc giá bán.",
                        ThumbnailUrl = "/images/products/galaxy-s24.jpg",
                        IsPublished = true,
                        PublishedAt = DateTime.Now.AddDays(-2),
                        CreatedAt = DateTime.Now.AddDays(-2),
                        UpdatedAt = DateTime.Now.AddDays(-2)
                    }
                );
            }

            // Dòng dưới lưu các thay đổi từ DbContext xuống SQL Server.
            context.SaveChanges();
        }

        // Dòng dưới khai báo biến/hằng dùng chung trong class để các hàm tái sử dụng.
        private static string NormalizeEmail(string? email)
        {
            // Dòng dưới trả kết quả về nơi gọi hàm/action.
            return string.IsNullOrWhiteSpace(email)
                ? string.Empty
                : email.Trim().ToLowerInvariant();
        }
    }
}
