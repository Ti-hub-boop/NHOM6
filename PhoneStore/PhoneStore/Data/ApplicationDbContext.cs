/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Data/ApplicationDbContext.cs
 * Tầng xử lý     : Data - kết nối database và cấu hình quan hệ
 * Người phụ trách: Đức Anh
 * Chức năng      : File này khai báo DbSet và cấu hình quan hệ giữa các bảng trong SQL Server.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using Microsoft.EntityFrameworkCore;
using PhoneStore.Models;

namespace PhoneStore.Data
{
    /// <summary>
    /// Lớp ApplicationDbContext.
    /// Cách hoạt động:
    /// - Lớp này là cầu nối giữa C# và SQL Server, khai báo DbSet và cấu hình quan hệ giữa các entity bằng Entity Framework Core.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Mục đích: Hàm/action ApplicationDbContext dùng để thực hiện nghiệp vụ ApplicationDbContext bằng cách nhận dữ liệu đầu vào, xử lý trong class hiện tại và trả kết quả cho nơi gọi.
        /// Cách hoạt động: Nhận dữ liệu từ route/query/form hoặc service, xử lý theo nghiệp vụ, sau đó trả View/Redirect/JSON hoặc lưu database.
        /// Dữ liệu vào: Xem trực tiếp các tham số ở khai báo hàm ngay bên dưới.
        /// Kết quả: Dữ liệu được trả về giao diện hoặc được cập nhật vào hệ thống.
        /// Người phụ trách: Đức Anh.
        /// </summary>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Thuộc tính Categories lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public DbSet<Category> Categories { get; set; }
        // Thuộc tính Products lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public DbSet<Product> Products { get; set; }
        // Thuộc tính ProductImages lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public DbSet<ProductImage> ProductImages { get; set; }
        // Thuộc tính Orders lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public DbSet<Order> Orders { get; set; }
        // Thuộc tính OrderItems lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public DbSet<OrderItem> OrderItems { get; set; }
        // Thuộc tính PaymentSettings lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public DbSet<PaymentSetting> PaymentSettings { get; set; }
        // Thuộc tính UserAccounts lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public DbSet<UserAccount> UserAccounts { get; set; }
        // Thuộc tính BlogPosts lưu dữ liệu cần thiết để entity/ViewModel hoạt động và truyền dữ liệu giữa các tầng.
        public DbSet<BlogPost> BlogPosts { get; set; }
        // Thuộc tính TradeInRequests lưu các phiếu khách gửi từ chức năng thu cũ lên đời.
        public DbSet<TradeInRequest> TradeInRequests { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Product>()
                .Property(p => p.OriginalPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Product>()
                .Property(p => p.Ram)
                .HasMaxLength(80);

            modelBuilder.Entity<Product>()
                .Property(p => p.Storage)
                .HasMaxLength(80);

            modelBuilder.Entity<Product>()
                .Property(p => p.Color)
                .HasMaxLength(120);

            modelBuilder.Entity<Product>()
                .Property(p => p.Screen)
                .HasMaxLength(255);

            modelBuilder.Entity<Product>()
                .Property(p => p.Camera)
                .HasMaxLength(255);

            modelBuilder.Entity<Product>()
                .Property(p => p.Battery)
                .HasMaxLength(160);

            modelBuilder.Entity<Product>()
                .Property(p => p.Chip)
                .HasMaxLength(160);

            modelBuilder.Entity<Product>()
                .Property(p => p.OperatingSystem)
                .HasMaxLength(120);

            modelBuilder.Entity<Product>()
                .Property(p => p.ProductCode)
                .HasMaxLength(64);

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.ProductCode)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .Property(c => c.Slug)
                .HasMaxLength(160);

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Slug)
                .IsUnique();

            modelBuilder.Entity<BlogPost>()
                .Property(b => b.Slug)
                .HasMaxLength(200);

            modelBuilder.Entity<BlogPost>()
                .HasIndex(b => b.Slug)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .Property(o => o.OrderCode)
                .HasMaxLength(64);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderCode)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<TradeInRequest>()
                .Property(t => t.OriginalPurchasePrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<TradeInRequest>()
                .Property(t => t.EstimatedTradeInPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<TradeInRequest>()
                .Property(t => t.RequestCode)
                .HasMaxLength(64);

            modelBuilder.Entity<TradeInRequest>()
                .HasIndex(t => t.RequestCode)
                .IsUnique();

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.UserAccount)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserAccount>()
                .Property(u => u.Email)
                .HasMaxLength(255);

            modelBuilder.Entity<UserAccount>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<WishlistItem>()
                .HasOne(w => w.UserAccount)
                .WithMany(u => u.WishlistItems)
                .HasForeignKey(w => w.UserAccountId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WishlistItem>()
                .HasOne(w => w.Product)
                .WithMany(p => p.WishlistItems)
                .HasForeignKey(w => w.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WishlistItem>()
                .HasIndex(w => new { w.UserAccountId, w.ProductId })
                .IsUnique()
                .HasDatabaseName("IX_WishlistItems_UserAccountId_ProductId");
        }
    }
}
