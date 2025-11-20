using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportClub.Migrations
{
    /// <inheritdoc />
    public partial class DeleteLogicAndFilters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Athlete_TrainingGroup_TrainingGroupID",
                table: "Athlete");

            migrationBuilder.DropForeignKey(
                name: "FK_Fee_Athlete_AthleteID",
                table: "Fee");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalConsent_Athlete_AthleteID",
                table: "MedicalConsent");

            migrationBuilder.DropForeignKey(
                name: "FK_Practice_Coach_CoachID",
                table: "Practice");

            migrationBuilder.DropForeignKey(
                name: "FK_Presence_Athlete_AthleteID",
                table: "Presence");

            migrationBuilder.DropForeignKey(
                name: "FK_Presence_Practice_PracticeID",
                table: "Presence");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingGroup_Coach_CoachID",
                table: "TrainingGroup");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "TrainingGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Coach",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Athlete",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_Athlete_TrainingGroup_TrainingGroupID",
                table: "Athlete",
                column: "TrainingGroupID",
                principalTable: "TrainingGroup",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fee_Athlete_AthleteID",
                table: "Fee",
                column: "AthleteID",
                principalTable: "Athlete",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalConsent_Athlete_AthleteID",
                table: "MedicalConsent",
                column: "AthleteID",
                principalTable: "Athlete",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Practice_Coach_CoachID",
                table: "Practice",
                column: "CoachID",
                principalTable: "Coach",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Presence_Athlete_AthleteID",
                table: "Presence",
                column: "AthleteID",
                principalTable: "Athlete",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Presence_Practice_PracticeID",
                table: "Presence",
                column: "PracticeID",
                principalTable: "Practice",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingGroup_Coach_CoachID",
                table: "TrainingGroup",
                column: "CoachID",
                principalTable: "Coach",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Athlete_TrainingGroup_TrainingGroupID",
                table: "Athlete");

            migrationBuilder.DropForeignKey(
                name: "FK_Fee_Athlete_AthleteID",
                table: "Fee");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalConsent_Athlete_AthleteID",
                table: "MedicalConsent");

            migrationBuilder.DropForeignKey(
                name: "FK_Practice_Coach_CoachID",
                table: "Practice");

            migrationBuilder.DropForeignKey(
                name: "FK_Presence_Athlete_AthleteID",
                table: "Presence");

            migrationBuilder.DropForeignKey(
                name: "FK_Presence_Practice_PracticeID",
                table: "Presence");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingGroup_Coach_CoachID",
                table: "TrainingGroup");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "TrainingGroup");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Coach");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Athlete");

            migrationBuilder.AddForeignKey(
                name: "FK_Athlete_TrainingGroup_TrainingGroupID",
                table: "Athlete",
                column: "TrainingGroupID",
                principalTable: "TrainingGroup",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Fee_Athlete_AthleteID",
                table: "Fee",
                column: "AthleteID",
                principalTable: "Athlete",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalConsent_Athlete_AthleteID",
                table: "MedicalConsent",
                column: "AthleteID",
                principalTable: "Athlete",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Practice_Coach_CoachID",
                table: "Practice",
                column: "CoachID",
                principalTable: "Coach",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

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

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingGroup_Coach_CoachID",
                table: "TrainingGroup",
                column: "CoachID",
                principalTable: "Coach",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
