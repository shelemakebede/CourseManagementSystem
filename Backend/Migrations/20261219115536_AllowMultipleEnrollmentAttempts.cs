using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseManagement.Api.Migrations
{
    /// <inheritdoc />
    public partial class AllowMultipleEnrollmentAttempts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Enrollments_SectionID_StudentID",
                table: "Enrollments");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_SectionID_StudentID_AttemptNumber",
                table: "Enrollments",
                columns: new[] { "SectionID", "StudentID", "AttemptNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Enrollments_SectionID_StudentID_AttemptNumber",
                table: "Enrollments");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_SectionID_StudentID",
                table: "Enrollments",
                columns: new[] { "SectionID", "StudentID" },
                unique: true);
        }
    }
}
