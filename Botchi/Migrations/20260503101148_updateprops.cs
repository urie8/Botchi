using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Botchi.Migrations
{
    /// <inheritdoc />
    public partial class updateprops : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "HappinessIncreaseRate",
                table: "UserPets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "BaseHappinessIncreaseRate",
                table: "Pets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HappinessIncreaseRate",
                table: "UserPets");

            migrationBuilder.DropColumn(
                name: "BaseHappinessIncreaseRate",
                table: "Pets");
        }
    }
}
