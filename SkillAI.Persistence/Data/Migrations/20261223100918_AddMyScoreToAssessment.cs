using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillAI.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMyScoreToAssessment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MyScore",
                table: "Assessments",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MyScore",
                table: "Assessments");
        }
    }
}
