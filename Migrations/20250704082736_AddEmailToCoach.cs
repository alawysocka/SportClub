using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportClub.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailToCoach : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Coach",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Coach",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Coach_UserId",
                table: "Coach",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Coach_AspNetUsers_UserId",
                table: "Coach",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Coach_AspNetUsers_UserId",
                table: "Coach");

            migrationBuilder.DropIndex(
                name: "IX_Coach_UserId",
                table: "Coach");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Coach");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Coach");
        }
    }
}
