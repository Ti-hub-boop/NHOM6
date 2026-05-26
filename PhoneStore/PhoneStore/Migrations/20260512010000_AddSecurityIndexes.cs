/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Migrations/20260512010000_AddSecurityIndexes.cs
 * Tầng xử lý     : Migration - lịch sử thay đổi cấu trúc database
 * Người phụ trách: Đức Anh
 * Chức năng      : Thêm độ dài cột và unique index cho các mã/slug quan trọng để giảm dữ liệu trùng.
 * Cách hoạt động : Khi chạy Update-Database hoặc context.Database.Migrate(), migration này sẽ cập nhật schema SQL Server.
 * ========================================================= */

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PhoneStore.Data;

#nullable disable

namespace PhoneStore.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260512010000_AddSecurityIndexes")]
    public partial class AddSecurityIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"UPDATE Products SET ProductCode = CONCAT('SP', FORMAT(Id, '0000')) WHERE ProductCode IS NULL OR LTRIM(RTRIM(ProductCode)) = ''");
            migrationBuilder.Sql(@"UPDATE Categories SET Slug = CONCAT('category-', Id) WHERE Slug IS NULL OR LTRIM(RTRIM(Slug)) = ''");
            migrationBuilder.Sql(@"UPDATE BlogPosts SET Slug = CONCAT('blog-', Id) WHERE Slug IS NULL OR LTRIM(RTRIM(Slug)) = ''");
            migrationBuilder.Sql(@"UPDATE Orders SET OrderCode = CONCAT('ORD-', Id) WHERE OrderCode IS NULL OR LTRIM(RTRIM(OrderCode)) = ''");

            migrationBuilder.Sql(@"WITH Duplicates AS (SELECT Id, ROW_NUMBER() OVER(PARTITION BY ProductCode ORDER BY Id) AS RowNumber FROM Products) UPDATE p SET ProductCode = CONCAT(LEFT(p.ProductCode, 50), '-', p.Id) FROM Products p INNER JOIN Duplicates d ON p.Id = d.Id WHERE d.RowNumber > 1");
            migrationBuilder.Sql(@"WITH Duplicates AS (SELECT Id, ROW_NUMBER() OVER(PARTITION BY Slug ORDER BY Id) AS RowNumber FROM Categories) UPDATE c SET Slug = CONCAT(LEFT(c.Slug, 145), '-', c.Id) FROM Categories c INNER JOIN Duplicates d ON c.Id = d.Id WHERE d.RowNumber > 1");
            migrationBuilder.Sql(@"WITH Duplicates AS (SELECT Id, ROW_NUMBER() OVER(PARTITION BY Slug ORDER BY Id) AS RowNumber FROM BlogPosts) UPDATE b SET Slug = CONCAT(LEFT(b.Slug, 185), '-', b.Id) FROM BlogPosts b INNER JOIN Duplicates d ON b.Id = d.Id WHERE d.RowNumber > 1");
            migrationBuilder.Sql(@"WITH Duplicates AS (SELECT Id, ROW_NUMBER() OVER(PARTITION BY OrderCode ORDER BY Id) AS RowNumber FROM Orders) UPDATE o SET OrderCode = CONCAT(LEFT(o.OrderCode, 50), '-', o.Id) FROM Orders o INNER JOIN Duplicates d ON o.Id = d.Id WHERE d.RowNumber > 1");

            migrationBuilder.AlterColumn<string>(
                name: "ProductCode",
                table: "Products",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "Categories",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "BlogPosts",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "OrderCode",
                table: "Orders",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductCode",
                table: "Products",
                column: "ProductCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BlogPosts_Slug",
                table: "BlogPosts",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_ProductCode",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Slug",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_BlogPosts_Slug",
                table: "BlogPosts");

            migrationBuilder.DropIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders");

            migrationBuilder.AlterColumn<string>(
                name: "ProductCode",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(160)",
                oldMaxLength: 160);

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "BlogPosts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "OrderCode",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);
        }
    }
}
