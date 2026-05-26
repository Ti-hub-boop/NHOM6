using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PhoneStore.Data;

#nullable disable

namespace PhoneStore.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260521090000_AddProductAdvancedFeatures")]
    public partial class AddProductAdvancedFeatures : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "OriginalPrice",
                table: "Products",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(name: "Ram", table: "Products", type: "nvarchar(80)", maxLength: 80, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<string>(name: "Storage", table: "Products", type: "nvarchar(80)", maxLength: 80, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<string>(name: "Color", table: "Products", type: "nvarchar(120)", maxLength: 120, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<string>(name: "Screen", table: "Products", type: "nvarchar(255)", maxLength: 255, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<string>(name: "Camera", table: "Products", type: "nvarchar(255)", maxLength: 255, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<string>(name: "Battery", table: "Products", type: "nvarchar(160)", maxLength: 160, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<string>(name: "Chip", table: "Products", type: "nvarchar(160)", maxLength: 160, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<string>(name: "OperatingSystem", table: "Products", type: "nvarchar(120)", maxLength: 120, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<bool>(name: "IsFeatured", table: "Products", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "IsFlashSale", table: "Products", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<DateTime>(name: "CreatedAt", table: "Products", type: "datetime2", nullable: false, defaultValueSql: "GETDATE()");
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "Products", type: "datetime2", nullable: false, defaultValueSql: "GETDATE()");

            migrationBuilder.Sql(@"UPDATE Products SET ImageUrl = '/images/no-image.svg' WHERE ImageUrl IS NULL OR LTRIM(RTRIM(ImageUrl)) = '' OR ImageUrl IN ('/favicon.ico','/images/products/iphone15.jpg','/images/products/galaxy-s24.jpg','/images/products/airpods-pro-2.jpg','/images/products/sac-20w.jpg')");
            migrationBuilder.Sql(@"UPDATE Products SET OriginalPrice = CEILING((Price * 1.12) / 1000) * 1000 WHERE OriginalPrice IS NULL");

            migrationBuilder.Sql(@"UPDATE Products SET Ram = '6GB', Storage = '128GB', Color = N'Đen', Screen = '6.1 inch Super Retina XDR', Camera = '48MP', Battery = N'Pin dùng cả ngày', Chip = 'Apple A16 Bionic', OperatingSystem = 'iOS', IsFeatured = 1, IsFlashSale = 1 WHERE Name = 'iPhone 15'");
            migrationBuilder.Sql(@"UPDATE Products SET Ram = '8GB', Storage = '256GB', Color = N'Tím', Screen = '6.2 inch Dynamic AMOLED 2X', Camera = '50MP', Battery = '4000mAh', Chip = 'Snapdragon / Exynos', OperatingSystem = 'Android', IsFeatured = 1, IsFlashSale = 1 WHERE Name = 'Samsung Galaxy S24'");

            migrationBuilder.CreateTable(
                name: "WishlistItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserAccountId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WishlistItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WishlistItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WishlistItems_UserAccounts_UserAccountId",
                        column: x => x.UserAccountId,
                        principalTable: "UserAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(name: "IX_WishlistItems_ProductId", table: "WishlistItems", column: "ProductId");
            migrationBuilder.CreateIndex(name: "IX_WishlistItems_UserAccountId_ProductId", table: "WishlistItems", columns: new[] { "UserAccountId", "ProductId" }, unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "WishlistItems");
            migrationBuilder.DropColumn(name: "OriginalPrice", table: "Products");
            migrationBuilder.DropColumn(name: "Ram", table: "Products");
            migrationBuilder.DropColumn(name: "Storage", table: "Products");
            migrationBuilder.DropColumn(name: "Color", table: "Products");
            migrationBuilder.DropColumn(name: "Screen", table: "Products");
            migrationBuilder.DropColumn(name: "Camera", table: "Products");
            migrationBuilder.DropColumn(name: "Battery", table: "Products");
            migrationBuilder.DropColumn(name: "Chip", table: "Products");
            migrationBuilder.DropColumn(name: "OperatingSystem", table: "Products");
            migrationBuilder.DropColumn(name: "IsFeatured", table: "Products");
            migrationBuilder.DropColumn(name: "IsFlashSale", table: "Products");
            migrationBuilder.DropColumn(name: "CreatedAt", table: "Products");
            migrationBuilder.DropColumn(name: "UpdatedAt", table: "Products");
        }
    }
}
