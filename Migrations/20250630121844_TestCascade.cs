using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportClub.Migrations
{
    /// <inheritdoc />
    public partial class TestCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Presence_Athlete_AthleteID",
                table: "Presence");

            migrationBuilder.DropForeignKey(
                name: "FK_Presence_Practice_PracticeID",
                table: "Presence");

            migrationBuilder.AddForeignKey(
                name: "FK_Presence_Athlete_AthleteID",
                table: "Presence",
                column: "AthleteID",
                principalTable: "Athlete",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Presence_Practice_PracticeID",
                table: "Presence",
                column: "PracticeID",
                principalTable: "Practice",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Presence_Athlete_AthleteID",
                table: "Presence");

            migrationBuilder.DropForeignKey(
                name: "FK_Presence_Practice_PracticeID",
                table: "Presence");

            migrationBuilder.AddForeignKey(
                name: "FK_Presence_Athlete_AthleteID",
                table: "Presence",
                column: "AthleteID",
                principalTable: "Athlete",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Presence_Practice_PracticeID",
                table: "Presence",
                column: "PracticeID",
                principalTable: "Practice",
                principalColumn: "ID");
        }
    }
}
