using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillAI.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMaxStreakInProfileTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxStreak",
                table: "Profiles",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxStreak",
                table: "Profiles");
        }
    }
}