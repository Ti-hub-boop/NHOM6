/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Migrations/20260512020000_AddTradeInRequests.cs
 * Tầng xử lý     : Migration - lịch sử thay đổi cấu trúc database
 * Người phụ trách: Đức Anh
 * Chức năng      : Thêm bảng TradeInRequests để lưu phiếu thu cũ lên đời của khách hàng.
 * Cách hoạt động : Khi chạy context.Database.Migrate(), migration này tạo bảng mới và unique index cho mã phiếu.
 * ========================================================= */

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PhoneStore.Data;

#nullable disable

namespace PhoneStore.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260512020000_AddTradeInRequests")]
    public partial class AddTradeInRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TradeInRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestCode = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OldDeviceName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Storage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScreenStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BatteryStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HasOriginalBox = table.Column<bool>(type: "bit", nullable: false),
                    HasCharger = table.Column<bool>(type: "bit", nullable: false),
                    OriginalPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstimatedTradeInPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TargetProductId = table.Column<int>(type: "int", nullable: true),
                    TargetProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeInRequests", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TradeInRequests_RequestCode",
                table: "TradeInRequests",
                column: "RequestCode",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TradeInRequests");
        }
    }
}
