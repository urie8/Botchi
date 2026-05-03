using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Botchi.Migrations
{
    /// <inheritdoc />
    public partial class changeprops : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "HealthIncreaseRate",
                table: "UserPets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "BaseHealthIncreaseRate",
                table: "Pets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HealthIncreaseRate",
                table: "UserPets");

            migrationBuilder.DropColumn(
                name: "BaseHealthIncreaseRate",
                table: "Pets");
        }
    }
}
