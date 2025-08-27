using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jahesh.SmartWallet.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TransactionPocketBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Balance_Amount",
                table: "Transactions",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Balance_CurrencyCode",
                table: "Transactions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Balance_Amount",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Balance_CurrencyCode",
                table: "Transactions");
        }
    }
}