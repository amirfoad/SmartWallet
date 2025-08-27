using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jahesh.SmartWallet.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDeafultTagForPocket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDefault",
                table: "Pockets",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDefault",
                table: "Pockets");
        }
    }
}