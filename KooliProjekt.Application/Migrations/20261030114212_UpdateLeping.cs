using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KooliProjekt.Application.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLeping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AutoId",
                table: "Lepingud",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lepingud_AutoId",
                table: "Lepingud",
                column: "AutoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lepingud_Autod_AutoId",
                table: "Lepingud",
                column: "AutoId",
                principalTable: "Autod",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lepingud_Autod_AutoId",
                table: "Lepingud");

            migrationBuilder.DropIndex(
                name: "IX_Lepingud_AutoId",
                table: "Lepingud");

            migrationBuilder.DropColumn(
                name: "AutoId",
                table: "Lepingud");
        }
    }
}
