/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Migrations/20260402024349_AddPaymentSettings.cs
 * Tầng xử lý     : Migration - lịch sử thay đổi cấu trúc database
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng 20260402024349_AddPaymentSettings trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneStore.Migrations
{
    /// <summary>
    /// Lớp AddPaymentSettings.
    /// Cách hoạt động:
    /// - Lớp AddPaymentSettings thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public partial class AddPaymentSettings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PaymentSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BankAccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BankAccountHolder = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BankQrImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MomoPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MomoAccountName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MomoQrImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransferNotePrefix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    // Dòng dưới gán hoặc cập nhật giá trị cho biến/thuộc tính.
                    table.PrimaryKey("PK_PaymentSettings", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PaymentSettings");
        }
    }
}
