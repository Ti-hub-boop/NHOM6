using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneStore.Migrations
{
    /// <summary>
    /// Migration này dọn các dòng PaymentSettings rỗng/thừa để admin và trang khách hàng đọc cùng một cấu hình thanh toán.
    /// </summary>
    public partial class FixPaymentSettingsSingleton : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[PaymentSettings]', N'U') IS NOT NULL
BEGIN
    ;WITH RankedPaymentSettings AS
    (
        SELECT
            Id,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE
                        WHEN ISNULL(BankName, '') <> ''
                          OR ISNULL(BankAccountNumber, '') <> ''
                          OR ISNULL(BankAccountHolder, '') <> ''
                          OR ISNULL(BankQrImageUrl, '') <> ''
                          OR ISNULL(MomoPhoneNumber, '') <> ''
                          OR ISNULL(MomoAccountName, '') <> ''
                          OR ISNULL(MomoQrImageUrl, '') <> ''
                        THEN 1 ELSE 0
                    END DESC,
                    UpdatedAt DESC,
                    Id DESC
            ) AS RowNumber
        FROM PaymentSettings
    )
    DELETE FROM PaymentSettings
    WHERE Id IN (SELECT Id FROM RankedPaymentSettings WHERE RowNumber > 1);
END
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
