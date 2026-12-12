using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLL.Migrations
{
    /// <inheritdoc />
    public partial class AddStripeEventId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StripeEventId",
                table: "PaymentTransactions",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_StripeEventId",
                table: "PaymentTransactions",
                column: "StripeEventId",
                unique: true,
                filter: "[StripeEventId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PaymentTransactions_StripeEventId",
                table: "PaymentTransactions");

            migrationBuilder.DropColumn(
                name: "StripeEventId",
                table: "PaymentTransactions");
        }
    }
}
