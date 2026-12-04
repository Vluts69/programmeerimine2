using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KooliProjekt.Application.Migrations
{
    /// <inheritdoc />
    public partial class _0412base : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "Tootajad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Tootajad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Tootajad",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LepingId",
                table: "Autod",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Autod_LepingId",
                table: "Autod",
                column: "LepingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Autod_Lepingud_LepingId",
                table: "Autod",
                column: "LepingId",
                principalTable: "Lepingud",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Autod_Lepingud_LepingId",
                table: "Autod");

            migrationBuilder.DropIndex(
                name: "IX_Autod_LepingId",
                table: "Autod");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "Tootajad");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Tootajad");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Tootajad");

            migrationBuilder.DropColumn(
                name: "LepingId",
                table: "Autod");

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
    }
}
