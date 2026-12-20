using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CourseManagement.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AcademicYears",
                columns: table => new
                {
                    AcademicYearID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YearName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicYears", x => x.AcademicYearID);
                    table.CheckConstraint("CK_AcademicYears_Dates", "[EndDate] > [StartDate]");
                    table.CheckConstraint("CK_AcademicYears_Status", "[Status] IN ('Planned','Active','Completed')");
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "GradeScales",
                columns: table => new
                {
                    GradeScaleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcademicYearID = table.Column<int>(type: "int", nullable: true),
                    ScaleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeScales", x => x.GradeScaleID);
                    table.ForeignKey(
                        name: "FK_GradeScales_AcademicYears_AcademicYearID",
                        column: x => x.AcademicYearID,
                        principalTable: "AcademicYears",
                        principalColumn: "AcademicYearID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Semesters",
                columns: table => new
                {
                    SemesterID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcademicYearID = table.Column<int>(type: "int", nullable: false),
                    SemesterName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RegistrationStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RegistrationEndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Semesters", x => x.SemesterID);
                    table.CheckConstraint("CK_Semesters_Dates", "[EndDate] > [StartDate]");
                    table.CheckConstraint("CK_Semesters_RegistrationDates", "[RegistrationEndDate] >= [RegistrationStartDate]");
                    table.CheckConstraint("CK_Semesters_Status", "[Status] IN ('Planned','Open','Closed','Completed')");
                    table.ForeignKey(
                        name: "FK_Semesters_AcademicYears_AcademicYearID",
                        column: x => x.AcademicYearID,
                        principalTable: "AcademicYears",
                        principalColumn: "AcademicYearID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GradeScaleDetails",
                columns: table => new
                {
                    GradeScaleDetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeScaleID = table.Column<int>(type: "int", nullable: false),
                    LetterGrade = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    MinimumMark = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    MaximumMark = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    GradePoint = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    IsPassing = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeScaleDetails", x => x.GradeScaleDetailID);
                    table.CheckConstraint("CK_GradeScaleDetails_Max", "[MaximumMark] >= [MinimumMark] AND [MaximumMark] <= 100");
                    table.CheckConstraint("CK_GradeScaleDetails_Min", "[MinimumMark] >= 0 AND [MinimumMark] <= 100");
                    table.CheckConstraint("CK_GradeScaleDetails_Point", "[GradePoint] >= 0 AND [GradePoint] <= 4");
                    table.ForeignKey(
                        name: "FK_GradeScaleDetails_GradeScales_GradeScaleID",
                        column: x => x.GradeScaleID,
                        principalTable: "GradeScales",
                        principalColumn: "GradeScaleID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    AuditLogID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RecordID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.AuditLogID);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DepartmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadUserID = table.Column<int>(type: "int", nullable: true),
                    DepartmentCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DepartmentName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DepartmentID);
                    table.ForeignKey(
                        name: "FK_Departments_Users_HeadUserID",
                        column: x => x.HeadUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    CourseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    CourseCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CourseTitle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreditHours = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    CourseLevel = table.Column<byte>(type: "tinyint", nullable: true),
                    CourseCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.CourseID);
                    table.CheckConstraint("CK_Courses_Category", "[CourseCategory] IN ('Core','Elective')");
                    table.CheckConstraint("CK_Courses_CreditHours", "[CreditHours] > 0");
                    table.CheckConstraint("CK_Courses_Level", "[CourseLevel] IS NULL OR [CourseLevel] BETWEEN 1 AND 6");
                    table.ForeignKey(
                        name: "FK_Courses_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "DepartmentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Instructors",
                columns: table => new
                {
                    InstructorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    EmployeeNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    AcademicTitle = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instructors", x => x.InstructorID);
                    table.ForeignKey(
                        name: "FK_Instructors_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "DepartmentID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Instructors_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Programs",
                columns: table => new
                {
                    ProgramID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    ProgramCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ProgramName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DurationYears = table.Column<byte>(type: "tinyint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programs", x => x.ProgramID);
                    table.CheckConstraint("CK_Programs_DurationYears", "[DurationYears] > 0");
                    table.ForeignKey(
                        name: "FK_Programs_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "DepartmentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CoursePrerequisites",
                columns: table => new
                {
                    CoursePrerequisiteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    PrerequisiteCourseID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoursePrerequisites", x => x.CoursePrerequisiteID);
                    table.CheckConstraint("CK_CoursePrerequisites_NotSelf", "[CourseID] <> [PrerequisiteCourseID]");
                    table.ForeignKey(
                        name: "FK_CoursePrerequisites_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoursePrerequisites_Courses_PrerequisiteCourseID",
                        column: x => x.PrerequisiteCourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseOfferings",
                columns: table => new
                {
                    OfferingID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    SemesterID = table.Column<int>(type: "int", nullable: false),
                    ProgramID = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseOfferings", x => x.OfferingID);
                    table.CheckConstraint("CK_CourseOfferings_Status", "[Status] IN ('Planned','Open','Closed','Completed','Cancelled')");
                    table.ForeignKey(
                        name: "FK_CourseOfferings_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseOfferings_Programs_ProgramID",
                        column: x => x.ProgramID,
                        principalTable: "Programs",
                        principalColumn: "ProgramID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseOfferings_Semesters_SemesterID",
                        column: x => x.SemesterID,
                        principalTable: "Semesters",
                        principalColumn: "SemesterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Curricula",
                columns: table => new
                {
                    CurriculumID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgramID = table.Column<int>(type: "int", nullable: false),
                    EffectiveFromAcademicYearID = table.Column<int>(type: "int", nullable: false),
                    EffectiveToAcademicYearID = table.Column<int>(type: "int", nullable: true),
                    VersionCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Curricula", x => x.CurriculumID);
                    table.ForeignKey(
                        name: "FK_Curricula_AcademicYears_EffectiveFromAcademicYearID",
                        column: x => x.EffectiveFromAcademicYearID,
                        principalTable: "AcademicYears",
                        principalColumn: "AcademicYearID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Curricula_AcademicYears_EffectiveToAcademicYearID",
                        column: x => x.EffectiveToAcademicYearID,
                        principalTable: "AcademicYears",
                        principalColumn: "AcademicYearID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Curricula_Programs_ProgramID",
                        column: x => x.ProgramID,
                        principalTable: "Programs",
                        principalColumn: "ProgramID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    ProgramID = table.Column<int>(type: "int", nullable: false),
                    AdmissionAcademicYearID = table.Column<int>(type: "int", nullable: false),
                    StudentNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EnrollmentStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentID);
                    table.CheckConstraint("CK_Students_EnrollmentStatus", "[EnrollmentStatus] IN ('Active','Graduated','Suspended','Withdrawn')");
                    table.CheckConstraint("CK_Students_Gender", "[Gender] IS NULL OR [Gender] IN ('Male','Female','Other','NotSpecified')");
                    table.ForeignKey(
                        name: "FK_Students_AcademicYears_AdmissionAcademicYearID",
                        column: x => x.AdmissionAcademicYearID,
                        principalTable: "AcademicYears",
                        principalColumn: "AcademicYearID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Students_Programs_ProgramID",
                        column: x => x.ProgramID,
                        principalTable: "Programs",
                        principalColumn: "ProgramID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Students_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseSections",
                columns: table => new
                {
                    SectionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferingID = table.Column<int>(type: "int", nullable: false),
                    SectionCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSections", x => x.SectionID);
                    table.CheckConstraint("CK_CourseSections_Capacity", "[Capacity] > 0");
                    table.CheckConstraint("CK_CourseSections_Status", "[Status] IN ('Open','Full','Closed','Completed','Cancelled')");
                    table.ForeignKey(
                        name: "FK_CourseSections_CourseOfferings_OfferingID",
                        column: x => x.OfferingID,
                        principalTable: "CourseOfferings",
                        principalColumn: "OfferingID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CurriculumCourses",
                columns: table => new
                {
                    CurriculumCourseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurriculumID = table.Column<int>(type: "int", nullable: false),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    StudyYear = table.Column<byte>(type: "tinyint", nullable: false),
                    RecommendedSemester = table.Column<byte>(type: "tinyint", nullable: false),
                    CourseType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurriculumCourses", x => x.CurriculumCourseID);
                    table.CheckConstraint("CK_CurriculumCourses_Semester", "[RecommendedSemester] IN (1,2)");
                    table.CheckConstraint("CK_CurriculumCourses_StudyYear", "[StudyYear] BETWEEN 1 AND 6");
                    table.CheckConstraint("CK_CurriculumCourses_Type", "[CourseType] IN ('Core','Elective')");
                    table.ForeignKey(
                        name: "FK_CurriculumCourses_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CurriculumCourses_Curricula_CurriculumID",
                        column: x => x.CurriculumID,
                        principalTable: "Curricula",
                        principalColumn: "CurriculumID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssessmentComponents",
                columns: table => new
                {
                    AssessmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectionID = table.Column<int>(type: "int", nullable: false),
                    AssessmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaximumMark = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    WeightPercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    DisplayOrder = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentComponents", x => x.AssessmentID);
                    table.CheckConstraint("CK_AssessmentComponents_Max", "[MaximumMark] > 0");
                    table.CheckConstraint("CK_AssessmentComponents_Order", "[DisplayOrder] > 0");
                    table.CheckConstraint("CK_AssessmentComponents_Weight", "[WeightPercentage] > 0 AND [WeightPercentage] <= 100");
                    table.ForeignKey(
                        name: "FK_AssessmentComponents_CourseSections_SectionID",
                        column: x => x.SectionID,
                        principalTable: "CourseSections",
                        principalColumn: "SectionID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Enrollments",
                columns: table => new
                {
                    EnrollmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectionID = table.Column<int>(type: "int", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    AttemptNumber = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1),
                    EnrollmentStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedByUserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollments", x => x.EnrollmentID);
                    table.CheckConstraint("CK_Enrollments_Attempt", "[AttemptNumber] > 0");
                    table.CheckConstraint("CK_Enrollments_Status", "[EnrollmentStatus] IN ('Pending','Enrolled','Dropped','Withdrawn','Completed')");
                    table.ForeignKey(
                        name: "FK_Enrollments_CourseSections_SectionID",
                        column: x => x.SectionID,
                        principalTable: "CourseSections",
                        principalColumn: "SectionID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enrollments_Students_StudentID",
                        column: x => x.StudentID,
                        principalTable: "Students",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enrollments_Users_CreatedByUserID",
                        column: x => x.CreatedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstructorAssignments",
                columns: table => new
                {
                    AssignmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectionID = table.Column<int>(type: "int", nullable: false),
                    InstructorID = table.Column<int>(type: "int", nullable: false),
                    AssignedByUserID = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstructorAssignments", x => x.AssignmentID);
                    table.ForeignKey(
                        name: "FK_InstructorAssignments_CourseSections_SectionID",
                        column: x => x.SectionID,
                        principalTable: "CourseSections",
                        principalColumn: "SectionID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstructorAssignments_Instructors_InstructorID",
                        column: x => x.InstructorID,
                        principalTable: "Instructors",
                        principalColumn: "InstructorID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstructorAssignments_Users_AssignedByUserID",
                        column: x => x.AssignedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FinalGrades",
                columns: table => new
                {
                    FinalGradeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnrollmentID = table.Column<int>(type: "int", nullable: false),
                    GradeScaleDetailID = table.Column<int>(type: "int", nullable: true),
                    FinalMark = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    GradeStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Draft"),
                    SubmittedByUserID = table.Column<int>(type: "int", nullable: true),
                    ApprovedByUserID = table.Column<int>(type: "int", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalGrades", x => x.FinalGradeID);
                    table.CheckConstraint("CK_FinalGrades_Mark", "[FinalMark] >= 0 AND [FinalMark] <= 100");
                    table.CheckConstraint("CK_FinalGrades_Status", "[GradeStatus] IN ('Draft','Submitted','Approved','Rejected','Published')");
                    table.ForeignKey(
                        name: "FK_FinalGrades_Enrollments_EnrollmentID",
                        column: x => x.EnrollmentID,
                        principalTable: "Enrollments",
                        principalColumn: "EnrollmentID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinalGrades_GradeScaleDetails_GradeScaleDetailID",
                        column: x => x.GradeScaleDetailID,
                        principalTable: "GradeScaleDetails",
                        principalColumn: "GradeScaleDetailID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinalGrades_Users_ApprovedByUserID",
                        column: x => x.ApprovedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinalGrades_Users_SubmittedByUserID",
                        column: x => x.SubmittedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentAssessmentMarks",
                columns: table => new
                {
                    MarkID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentID = table.Column<int>(type: "int", nullable: false),
                    EnrollmentID = table.Column<int>(type: "int", nullable: false),
                    MarkObtained = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    RecordedByInstructorID = table.Column<int>(type: "int", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAssessmentMarks", x => x.MarkID);
                    table.CheckConstraint("CK_StudentAssessmentMarks_Mark", "[MarkObtained] >= 0");
                    table.ForeignKey(
                        name: "FK_StudentAssessmentMarks_AssessmentComponents_AssessmentID",
                        column: x => x.AssessmentID,
                        principalTable: "AssessmentComponents",
                        principalColumn: "AssessmentID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentAssessmentMarks_Enrollments_EnrollmentID",
                        column: x => x.EnrollmentID,
                        principalTable: "Enrollments",
                        principalColumn: "EnrollmentID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentAssessmentMarks_Instructors_RecordedByInstructorID",
                        column: x => x.RecordedByInstructorID,
                        principalTable: "Instructors",
                        principalColumn: "InstructorID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleID", "Description", "RoleName" },
                values: new object[,]
                {
                    { 1, "Manages the overall system.", "Administrator" },
                    { 2, "Manages academic activities within a department.", "Department Head" },
                    { 3, "Manages assigned courses, assessments, and grades.", "Instructor" },
                    { 4, "Views personal courses, assessments, and published grades.", "Student" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicYears_YearName",
                table: "AcademicYears",
                column: "YearName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentComponents_SectionID_AssessmentName",
                table: "AssessmentComponents",
                columns: new[] { "SectionID", "AssessmentName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserID",
                table: "AuditLogs",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseOfferings_CourseID_SemesterID_ProgramID",
                table: "CourseOfferings",
                columns: new[] { "CourseID", "SemesterID", "ProgramID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseOfferings_ProgramID",
                table: "CourseOfferings",
                column: "ProgramID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseOfferings_SemesterID",
                table: "CourseOfferings",
                column: "SemesterID");

            migrationBuilder.CreateIndex(
                name: "IX_CoursePrerequisites_CourseID_PrerequisiteCourseID",
                table: "CoursePrerequisites",
                columns: new[] { "CourseID", "PrerequisiteCourseID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CoursePrerequisites_PrerequisiteCourseID",
                table: "CoursePrerequisites",
                column: "PrerequisiteCourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CourseCode",
                table: "Courses",
                column: "CourseCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Courses_DepartmentID",
                table: "Courses",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSections_OfferingID_SectionCode",
                table: "CourseSections",
                columns: new[] { "OfferingID", "SectionCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Curricula_EffectiveFromAcademicYearID",
                table: "Curricula",
                column: "EffectiveFromAcademicYearID");

            migrationBuilder.CreateIndex(
                name: "IX_Curricula_EffectiveToAcademicYearID",
                table: "Curricula",
                column: "EffectiveToAcademicYearID");

            migrationBuilder.CreateIndex(
                name: "IX_Curricula_ProgramID_VersionCode",
                table: "Curricula",
                columns: new[] { "ProgramID", "VersionCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CurriculumCourses_CourseID",
                table: "CurriculumCourses",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_CurriculumCourses_CurriculumID_CourseID",
                table: "CurriculumCourses",
                columns: new[] { "CurriculumID", "CourseID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_DepartmentCode",
                table: "Departments",
                column: "DepartmentCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_HeadUserID",
                table: "Departments",
                column: "HeadUserID",
                unique: true,
                filter: "[HeadUserID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CreatedByUserID",
                table: "Enrollments",
                column: "CreatedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_SectionID_StudentID",
                table: "Enrollments",
                columns: new[] { "SectionID", "StudentID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentID",
                table: "Enrollments",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalGrades_ApprovedByUserID",
                table: "FinalGrades",
                column: "ApprovedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalGrades_EnrollmentID",
                table: "FinalGrades",
                column: "EnrollmentID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinalGrades_GradeScaleDetailID",
                table: "FinalGrades",
                column: "GradeScaleDetailID");

            migrationBuilder.CreateIndex(
                name: "IX_FinalGrades_SubmittedByUserID",
                table: "FinalGrades",
                column: "SubmittedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_GradeScaleDetails_GradeScaleID_LetterGrade",
                table: "GradeScaleDetails",
                columns: new[] { "GradeScaleID", "LetterGrade" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GradeScales_OneActiveGeneral",
                table: "GradeScales",
                column: "AcademicYearID",
                unique: true,
                filter: "[IsActive] = 1 AND [AcademicYearID] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GradeScales_OneActivePerAcademicYear",
                table: "GradeScales",
                column: "AcademicYearID",
                unique: true,
                filter: "[IsActive] = 1 AND [AcademicYearID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InstructorAssignments_AssignedByUserID",
                table: "InstructorAssignments",
                column: "AssignedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_InstructorAssignments_InstructorID",
                table: "InstructorAssignments",
                column: "InstructorID");

            migrationBuilder.CreateIndex(
                name: "IX_InstructorAssignments_SectionID_InstructorID",
                table: "InstructorAssignments",
                columns: new[] { "SectionID", "InstructorID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_DepartmentID",
                table: "Instructors",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_EmployeeNumber",
                table: "Instructors",
                column: "EmployeeNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_UserID",
                table: "Instructors",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Programs_DepartmentID",
                table: "Programs",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_Programs_ProgramCode",
                table: "Programs",
                column: "ProgramCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_RoleName",
                table: "Roles",
                column: "RoleName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Semesters_AcademicYearID_SemesterName",
                table: "Semesters",
                columns: new[] { "AcademicYearID", "SemesterName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentAssessmentMarks_AssessmentID_EnrollmentID",
                table: "StudentAssessmentMarks",
                columns: new[] { "AssessmentID", "EnrollmentID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentAssessmentMarks_EnrollmentID",
                table: "StudentAssessmentMarks",
                column: "EnrollmentID");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAssessmentMarks_RecordedByInstructorID",
                table: "StudentAssessmentMarks",
                column: "RecordedByInstructorID");

            migrationBuilder.CreateIndex(
                name: "IX_Students_AdmissionAcademicYearID",
                table: "Students",
                column: "AdmissionAcademicYearID");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ProgramID",
                table: "Students",
                column: "ProgramID");

            migrationBuilder.CreateIndex(
                name: "IX_Students_StudentNumber",
                table: "Students",
                column: "StudentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_UserID",
                table: "Students",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleID",
                table: "Users",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "CoursePrerequisites");

            migrationBuilder.DropTable(
                name: "CurriculumCourses");

            migrationBuilder.DropTable(
                name: "FinalGrades");

            migrationBuilder.DropTable(
                name: "InstructorAssignments");

            migrationBuilder.DropTable(
                name: "StudentAssessmentMarks");

            migrationBuilder.DropTable(
                name: "Curricula");

            migrationBuilder.DropTable(
                name: "GradeScaleDetails");

            migrationBuilder.DropTable(
                name: "AssessmentComponents");

            migrationBuilder.DropTable(
                name: "Enrollments");

            migrationBuilder.DropTable(
                name: "Instructors");

            migrationBuilder.DropTable(
                name: "GradeScales");

            migrationBuilder.DropTable(
                name: "CourseSections");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "CourseOfferings");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Programs");

            migrationBuilder.DropTable(
                name: "Semesters");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "AcademicYears");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
