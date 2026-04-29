using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Botchi.Migrations
{
    /// <inheritdoc />
    public partial class NewProps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "HappinessDecayRate",
                table: "UserPets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "HealthDecayRate",
                table: "UserPets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "HungerIncreaseRate",
                table: "UserPets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "UserPets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "BaseHappinessDecayRate",
                table: "Pets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "BaseHealthDecayRate",
                table: "Pets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "BaseHungerIncreaseRate",
                table: "Pets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HappinessDecayRate",
                table: "UserPets");

            migrationBuilder.DropColumn(
                name: "HealthDecayRate",
                table: "UserPets");

            migrationBuilder.DropColumn(
                name: "HungerIncreaseRate",
                table: "UserPets");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "UserPets");

            migrationBuilder.DropColumn(
                name: "BaseHappinessDecayRate",
                table: "Pets");

            migrationBuilder.DropColumn(
                name: "BaseHealthDecayRate",
                table: "Pets");

            migrationBuilder.DropColumn(
                name: "BaseHungerIncreaseRate",
                table: "Pets");
        }
    }
}
