using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jahesh.SmartWallet.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserUniqueId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserUniqueId",
                table: "Wallets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserUniqueId",
                table: "Wallets");
        }
    }
}