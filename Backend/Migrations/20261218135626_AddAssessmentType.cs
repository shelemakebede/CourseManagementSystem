using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseManagement.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAssessmentType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssessmentType",
                table: "AssessmentComponents",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddCheckConstraint(
                name: "CK_AssessmentComponents_Type",
                table: "AssessmentComponents",
                sql: "[AssessmentType] IN ('Midterm', 'Assignment', 'FinalExam')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_AssessmentComponents_Type",
                table: "AssessmentComponents");

            migrationBuilder.DropColumn(
                name: "AssessmentType",
                table: "AssessmentComponents");
        }
    }
}
