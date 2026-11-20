using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KooliProjekt.Application.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AutoId",
                table: "Lepingud",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Lepingud",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Lepingud",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Autod",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Autod",
                type: "int",
                nullable: false,
                defaultValue: 0);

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

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Lepingud");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Lepingud");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Autod");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Autod");
        }
    }
}
