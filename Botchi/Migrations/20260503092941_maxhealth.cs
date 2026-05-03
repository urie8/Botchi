using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Botchi.Migrations
{
    /// <inheritdoc />
    public partial class maxhealth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "MaxHealth",
                table: "UserPets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxHealth",
                table: "UserPets");
        }
    }
}
