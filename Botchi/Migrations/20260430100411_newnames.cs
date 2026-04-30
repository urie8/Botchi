using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Botchi.Migrations
{
    /// <inheritdoc />
    public partial class newnames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserPets_AspNetUsers_UserModelId",
                table: "UserPets");

            migrationBuilder.DropForeignKey(
                name: "FK_UserPets_Pets_PetModelId",
                table: "UserPets");

            migrationBuilder.RenameColumn(
                name: "UserModelId",
                table: "UserPets",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "PetModelId",
                table: "UserPets",
                newName: "PetId");

            migrationBuilder.RenameIndex(
                name: "IX_UserPets_UserModelId",
                table: "UserPets",
                newName: "IX_UserPets_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserPets_PetModelId",
                table: "UserPets",
                newName: "IX_UserPets_PetId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserPets_AspNetUsers_UserId",
                table: "UserPets",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserPets_Pets_PetId",
                table: "UserPets",
                column: "PetId",
                principalTable: "Pets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserPets_AspNetUsers_UserId",
                table: "UserPets");

            migrationBuilder.DropForeignKey(
                name: "FK_UserPets_Pets_PetId",
                table: "UserPets");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "UserPets",
                newName: "UserModelId");

            migrationBuilder.RenameColumn(
                name: "PetId",
                table: "UserPets",
                newName: "PetModelId");

            migrationBuilder.RenameIndex(
                name: "IX_UserPets_UserId",
                table: "UserPets",
                newName: "IX_UserPets_UserModelId");

            migrationBuilder.RenameIndex(
                name: "IX_UserPets_PetId",
                table: "UserPets",
                newName: "IX_UserPets_PetModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserPets_AspNetUsers_UserModelId",
                table: "UserPets",
                column: "UserModelId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserPets_Pets_PetModelId",
                table: "UserPets",
                column: "PetModelId",
                principalTable: "Pets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
