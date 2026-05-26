/* =========================================================
 * CHÚ THÍCH ĐẦU FILE
 * File           : Migrations/20260403100000_AddAuthenticationFields.cs
 * Tầng xử lý     : Migration - lịch sử thay đổi cấu trúc database
 * Người phụ trách: Đức Anh
 * Chức năng      : File này phục vụ chức năng 20260403100000_AddAuthenticationFields trong website bán điện thoại.
 * Cách hoạt động :
 *   1. Nhận dữ liệu/yêu cầu từ phần liên quan trong mô hình MVC.
 *   2. Xử lý đúng trách nhiệm của file, không trộn lẫn nhiệm vụ với tầng khác.
 *   3. Phối hợp theo luồng: Trình duyệt gửi yêu cầu -> Controller xử lý -> Model/Data lấy dữ liệu -> View hiển thị -> Trình duyệt nhận kết quả.
 * Ghi chú        : Các dòng xử lý chính được chú thích ngay phía trên để giải thích đoạn đó làm gì và hoạt động như thế nào.
 * ========================================================= */

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PhoneStore.Data;

#nullable disable

namespace PhoneStore.Migrations
{
    // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
    [DbContext(typeof(ApplicationDbContext))]
    // Attribute bên dưới khai báo quyền truy cập, route hoặc phương thức HTTP cho class/action.
    [Migration("20260403100000_AddAuthenticationFields")]
    /// <summary>
    /// Lớp AddAuthenticationFields.
    /// Cách hoạt động:
    /// - Lớp AddAuthenticationFields thuộc phần Đức Anh phụ trách; lớp này gom dữ liệu hoặc xử lý đúng trách nhiệm của file trong mô hình MVC.
    /// - Người phụ trách: Đức Anh.
    /// </summary>
    public partial class AddAuthenticationFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "UserAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "UserAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "User");

            migrationBuilder.Sql(@"UPDATE UserAccounts
SET Email = LOWER(LTRIM(RTRIM(Email)))
WHERE Email IS NOT NULL");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "UserAccounts",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccounts_Email",
                table: "UserAccounts",
                column: "Email",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserAccounts_Email",
                table: "UserAccounts");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "UserAccounts");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "UserAccounts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.DropColumn(
                name: "Role",
                table: "UserAccounts");
        }
    }
}
