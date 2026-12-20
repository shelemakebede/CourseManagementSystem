
using CourseManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

using ProgramEntity = CourseManagement.Api.Models.Program;

namespace CourseManagement.Api.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    // =========================================================
    // 22 DATABASE ENTITIES
    // =========================================================

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<ProgramEntity> Programs => Set<ProgramEntity>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Curriculum> Curricula => Set<Curriculum>();
    public DbSet<CurriculumCourse> CurriculumCourses => Set<CurriculumCourse>();
    public DbSet<CoursePrerequisite> CoursePrerequisites => Set<CoursePrerequisite>();
    public DbSet<CourseOffering> CourseOfferings => Set<CourseOffering>();
    public DbSet<CourseSection> CourseSections => Set<CourseSection>();
    public DbSet<InstructorAssignment> InstructorAssignments => Set<InstructorAssignment>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<AssessmentComponent> AssessmentComponents => Set<AssessmentComponent>();
    public DbSet<StudentAssessmentMark> StudentAssessmentMarks => Set<StudentAssessmentMark>();
    public DbSet<GradeScale> GradeScales => Set<GradeScale>();
    public DbSet<GradeScaleDetail> GradeScaleDetails => Set<GradeScaleDetail>();
    public DbSet<FinalGrade> FinalGrades => Set<FinalGrade>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // =====================================================
        // 1. ROLES
        // =====================================================

       
b.Entity<Role>(e =>
{
    e.ToTable("Roles");
    e.HasKey(x => x.RoleID);

    e.HasIndex(x => x.RoleName)
        .IsUnique();

    e.Property(x => x.RoleName)
        .HasMaxLength(50)
        .IsRequired();

    e.Property(x => x.Description)
        .HasMaxLength(255);

    e.HasData(
        new Role
        {
            RoleID = 1,
            RoleName = SystemRoles.Administrator,
            Description = "Manages the overall system."
        },
        new Role
        {
            RoleID = 2,
            RoleName = SystemRoles.DepartmentHead,
            Description = "Manages academic activities within a department."
        },
        new Role
        {
            RoleID = 3,
            RoleName = SystemRoles.Instructor,
            Description = "Manages assigned courses, assessments, and grades."
        },
        new Role
        {
            RoleID = 4,
            RoleName = SystemRoles.Student,
            Description = "Views personal courses, assessments, and published grades."
        }
    );
});


        // =====================================================
        // 2. USERS
        // =====================================================

        b.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.UserID);

            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();

            e.Property(x => x.Username)
                .HasMaxLength(50)
                .IsRequired();

            e.Property(x => x.Email)
                .HasMaxLength(150)
                .IsRequired();

            e.Property(x => x.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            e.Property(x => x.IsActive)
                .HasDefaultValue(true);

            e.Property(x => x.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne(x => x.Role)
                .WithMany()
                .HasForeignKey(x => x.RoleID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 3. DEPARTMENTS
        // =====================================================

        b.Entity<Department>(e =>
        {
            e.ToTable("Departments");
            e.HasKey(x => x.DepartmentID);

            e.HasIndex(x => x.DepartmentCode).IsUnique();

            e.HasIndex(x => x.HeadUserID)
                .IsUnique()
                .HasFilter("[HeadUserID] IS NOT NULL");

            e.Property(x => x.DepartmentCode)
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.DepartmentName)
                .HasMaxLength(120)
                .IsRequired();

            e.Property(x => x.Description)
                .HasMaxLength(500);

            e.Property(x => x.IsActive)
                .HasDefaultValue(true);

            e.Property(x => x.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.HeadUserID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 4. PROGRAMS
        // =====================================================

               // =====================================================
        // 4. PROGRAMS
        // =====================================================

        b.Entity<ProgramEntity>(e =>
        {
            e.ToTable("Programs", t =>
            {
                t.HasCheckConstraint(
                    "CK_Programs_DurationYears",
                    "[DurationYears] > 0");
            });

            e.HasKey(x => x.ProgramID);

            e.HasIndex(x => x.ProgramCode)
                .IsUnique();

            e.Property(x => x.ProgramCode)
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.ProgramName)
                .HasMaxLength(120)
                .IsRequired();

            e.Property(x => x.Description)
                .HasMaxLength(500);

            e.Property(x => x.IsActive)
                .HasDefaultValue(true);

            e.HasOne<Department>()
                .WithMany()
                .HasForeignKey(x => x.DepartmentID)
                .OnDelete(DeleteBehavior.Restrict);
        });
        // =====================================================
        // 5. ACADEMIC YEARS
        // =====================================================

        

        b.Entity<AcademicYear>(e =>
        {
            e.ToTable("AcademicYears", t =>
            {
                t.HasCheckConstraint(
                    "CK_AcademicYears_Dates",
                    "[EndDate] > [StartDate]");

                t.HasCheckConstraint(
                    "CK_AcademicYears_Status",
                    "[Status] IN ('Planned','Active','Completed')");
            });

            e.HasKey(x => x.AcademicYearID);

            e.HasIndex(x => x.YearName)
                .IsUnique();

            e.Property(x => x.YearName)
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();
        });
        // =====================================================
        // 6. SEMESTERS
        // =====================================================

               b.Entity<Semester>(e =>
        {
            e.ToTable("Semesters", t =>
            {
                t.HasCheckConstraint(
                    "CK_Semesters_Dates",
                    "[EndDate] > [StartDate]");

                t.HasCheckConstraint(
                    "CK_Semesters_RegistrationDates",
                    "[RegistrationEndDate] >= [RegistrationStartDate]");

                t.HasCheckConstraint(
                    "CK_Semesters_Status",
                    "[Status] IN ('Planned','Open','Closed','Completed')");
            });

            e.HasKey(x => x.SemesterID);

            e.HasIndex(x => new { x.AcademicYearID, x.SemesterName })
                .IsUnique();

            e.Property(x => x.SemesterName)
                .HasMaxLength(30)
                .IsRequired();

            e.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();

            e.HasOne<AcademicYear>()
                .WithMany()
                .HasForeignKey(x => x.AcademicYearID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 7. STUDENTS
        // =====================================================

        b.Entity<Student>(e =>
        {
            e.ToTable("Students", t =>
            {
                t.HasCheckConstraint(
                    "CK_Students_Gender",
                    "[Gender] IS NULL OR [Gender] IN ('Male','Female','Other','NotSpecified')");

                t.HasCheckConstraint(
                    "CK_Students_EnrollmentStatus",
                    "[EnrollmentStatus] IN ('Active','Graduated','Suspended','Withdrawn')");
            });

            e.HasKey(x => x.StudentID);

            e.HasIndex(x => x.UserID).IsUnique();
            e.HasIndex(x => x.StudentNumber).IsUnique();

            e.Property(x => x.StudentNumber)
                .HasMaxLength(30)
                .IsRequired();

            e.Property(x => x.FirstName).HasMaxLength(60).IsRequired();
            e.Property(x => x.MiddleName).HasMaxLength(60);
            e.Property(x => x.LastName).HasMaxLength(60).IsRequired();
            e.Property(x => x.Gender).HasMaxLength(20);
            e.Property(x => x.PhoneNumber).HasMaxLength(20);

            e.Property(x => x.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<ProgramEntity>()
                .WithMany()
                .HasForeignKey(x => x.ProgramID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<AcademicYear>()
                .WithMany()
                .HasForeignKey(x => x.AdmissionAcademicYearID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 8. INSTRUCTORS
        // =====================================================

        b.Entity<Instructor>(e =>
        {
            e.ToTable("Instructors");
            e.HasKey(x => x.InstructorID);

            e.HasIndex(x => x.UserID).IsUnique();
            e.HasIndex(x => x.EmployeeNumber).IsUnique();

            e.Property(x => x.EmployeeNumber)
                .HasMaxLength(30)
                .IsRequired();

            e.Property(x => x.FirstName).HasMaxLength(60).IsRequired();
            e.Property(x => x.MiddleName).HasMaxLength(60);
            e.Property(x => x.LastName).HasMaxLength(60).IsRequired();
            e.Property(x => x.AcademicTitle).HasMaxLength(80);
            e.Property(x => x.PhoneNumber).HasMaxLength(20);

            e.Property(x => x.IsActive)
                .HasDefaultValue(true);

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<Department>()
                .WithMany()
                .HasForeignKey(x => x.DepartmentID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 9. COURSES
        // =====================================================

        b.Entity<Course>(e =>
        {
            e.ToTable("Courses", t =>
            {
                t.HasCheckConstraint(
                    "CK_Courses_CreditHours",
                    "[CreditHours] > 0");

                t.HasCheckConstraint(
                    "CK_Courses_Level",
                    "[CourseLevel] IS NULL OR [CourseLevel] BETWEEN 1 AND 6");

                t.HasCheckConstraint(
                    "CK_Courses_Category",
                    "[CourseCategory] IN ('Core','Elective')");
            });

            e.HasKey(x => x.CourseID);

            e.HasIndex(x => x.CourseCode).IsUnique();

            e.Property(x => x.CourseCode).HasMaxLength(20).IsRequired();
            e.Property(x => x.CourseTitle).HasMaxLength(150).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000);

            e.Property(x => x.CreditHours).HasPrecision(4, 1);

            e.Property(x => x.IsActive)
                .HasDefaultValue(true);

            e.Property(x => x.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne<Department>()
                .WithMany()
                .HasForeignKey(x => x.DepartmentID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 10. CURRICULA
        // =====================================================

        

        b.Entity<Curriculum>(e =>
        {
            e.ToTable("Curricula");
            e.HasKey(x => x.CurriculumID);

            e.HasIndex(x => new { x.ProgramID, x.VersionCode })
                .IsUnique();

            e.Property(x => x.VersionCode)
                .HasMaxLength(30)
                .IsRequired();

            e.Property(x => x.Description)
                .HasMaxLength(500);

            e.Property(x => x.IsActive)
                .HasDefaultValue(true);

            e.HasOne<ProgramEntity>()
                .WithMany()
                .HasForeignKey(x => x.ProgramID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<AcademicYear>()
                .WithMany()
                .HasForeignKey(x => x.EffectiveFromAcademicYearID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<AcademicYear>()
                .WithMany()
                .HasForeignKey(x => x.EffectiveToAcademicYearID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 11. CURRICULUM COURSES
        // =====================================================

        b.Entity<CurriculumCourse>(e =>
        {
            e.ToTable("CurriculumCourses", t =>
            {
                t.HasCheckConstraint(
                    "CK_CurriculumCourses_StudyYear",
                    "[StudyYear] BETWEEN 1 AND 6");

                t.HasCheckConstraint(
                    "CK_CurriculumCourses_Semester",
                    "[RecommendedSemester] IN (1,2)");

                t.HasCheckConstraint(
                    "CK_CurriculumCourses_Type",
                    "[CourseType] IN ('Core','Elective')");
            });

            e.HasKey(x => x.CurriculumCourseID);

            e.HasIndex(x => new { x.CurriculumID, x.CourseID })
                .IsUnique();

            e.Property(x => x.CourseType)
                .HasMaxLength(20)
                .IsRequired();

            e.HasOne<Curriculum>()
                .WithMany()
                .HasForeignKey(x => x.CurriculumID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<Course>()
                .WithMany()
                .HasForeignKey(x => x.CourseID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 12. COURSE PREREQUISITES
        // =====================================================

        b.Entity<CoursePrerequisite>(e =>
        {
            e.ToTable("CoursePrerequisites", t =>
            {
                t.HasCheckConstraint(
                    "CK_CoursePrerequisites_NotSelf",
                    "[CourseID] <> [PrerequisiteCourseID]");
            });

            e.HasKey(x => x.CoursePrerequisiteID);

            e.HasIndex(x => new { x.CourseID, x.PrerequisiteCourseID })
                .IsUnique();

            e.HasOne<Course>()
                .WithMany()
                .HasForeignKey(x => x.CourseID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<Course>()
                .WithMany()
                .HasForeignKey(x => x.PrerequisiteCourseID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 13. COURSE OFFERINGS
        // =====================================================

        b.Entity<CourseOffering>(e =>
        {
            e.ToTable("CourseOfferings", t =>
            {
                t.HasCheckConstraint(
                    "CK_CourseOfferings_Status",
                    "[Status] IN ('Planned','Open','Closed','Completed','Cancelled')");
            });

            e.HasKey(x => x.OfferingID);

            e.HasIndex(x => new { x.CourseID, x.SemesterID, x.ProgramID })
                .IsUnique();

            e.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne<Course>()
                .WithMany()
                .HasForeignKey(x => x.CourseID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<Semester>()
                .WithMany()
                .HasForeignKey(x => x.SemesterID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<ProgramEntity>()
                .WithMany()
                .HasForeignKey(x => x.ProgramID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 14. COURSE SECTIONS
        // =====================================================

        b.Entity<CourseSection>(e =>
        {
            e.ToTable("CourseSections", t =>
            {
                t.HasCheckConstraint(
                    "CK_CourseSections_Capacity",
                    "[Capacity] > 0");

                t.HasCheckConstraint(
                    "CK_CourseSections_Status",
                    "[Status] IN ('Open','Full','Closed','Completed','Cancelled')");
            });

            e.HasKey(x => x.SectionID);

            e.HasIndex(x => new { x.OfferingID, x.SectionCode })
                .IsUnique();

            e.Property(x => x.SectionCode)
                .HasMaxLength(20)
                .IsRequired();

            e.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();

            e.HasOne(x => x.Offering)
                .WithMany()
                .HasForeignKey(x => x.OfferingID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =====================================================
        // 15. INSTRUCTOR ASSIGNMENTS
        // =====================================================

        

        b.Entity<InstructorAssignment>(e =>
        {
            e.ToTable("InstructorAssignments");
            e.HasKey(x => x.AssignmentID);

            e.Property(x => x.AssignedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasIndex(x => new { x.SectionID, x.InstructorID })
                .IsUnique();

            e.HasOne<CourseSection>()
                .WithMany()
                .HasForeignKey(x => x.SectionID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<Instructor>()
                .WithMany()
                .HasForeignKey(x => x.InstructorID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.AssignedByUserID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        
        // =====================================================
        // 16. ENROLLMENTS
        // =====================================================

        b.Entity<Enrollment>(e =>
        {
            e.ToTable("Enrollments", t =>
            {
                t.HasCheckConstraint(
                    "CK_Enrollments_Attempt",
                    "[AttemptNumber] > 0");

                t.HasCheckConstraint(
                    "CK_Enrollments_Status",
                    "[EnrollmentStatus] IN ('Pending','Enrolled','Dropped','Withdrawn','Completed')");
            });

            e.HasKey(x => x.EnrollmentID);

            e.Property(x => x.EnrollmentDate)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            e.Property(x => x.AttemptNumber)
                .HasDefaultValue((byte)1);

            e.HasIndex(x => new
               {
                  x.SectionID,
                  x.StudentID,
                  x.AttemptNumber
               })
                 .IsUnique();

            e.Property(x => x.EnrollmentStatus)
                .HasMaxLength(20)
                .IsRequired();

            e.HasOne(x => x.Section)
                .WithMany()
                .HasForeignKey(x => x.SectionID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserID)
                .OnDelete(DeleteBehavior.Restrict);
        });


        
       
// =====================================================
// 17. ASSESSMENT COMPONENTS
// =====================================================

b.Entity<AssessmentComponent>(e =>
{
    e.ToTable("AssessmentComponents", t =>
    {
        t.HasCheckConstraint(
            "CK_AssessmentComponents_Max",
            "[MaximumMark] > 0");

        t.HasCheckConstraint(
            "CK_AssessmentComponents_Weight",
            "[WeightPercentage] > 0 AND [WeightPercentage] <= 100");

        t.HasCheckConstraint(
            "CK_AssessmentComponents_Order",
            "[DisplayOrder] > 0");

        t.HasCheckConstraint(
            "CK_AssessmentComponents_Type",
            "[AssessmentType] IN ('Midterm', 'Assignment', 'FinalExam')");
    });

    e.HasKey(x => x.AssessmentID);

    e.HasIndex(x => new { x.SectionID, x.AssessmentName })
        .IsUnique();

    e.Property(x => x.AssessmentName)
        .HasMaxLength(100)
        .IsRequired();

    e.Property(x => x.AssessmentType)
        .HasMaxLength(20)
        .IsRequired();

    e.Property(x => x.MaximumMark)
        .HasPrecision(6, 2);

    e.Property(x => x.WeightPercentage)
        .HasPrecision(5, 2);

    e.Property(x => x.DisplayOrder)
        .HasDefaultValue((byte)1);

    e.Property(x => x.CreatedAt)
        .HasDefaultValueSql("SYSUTCDATETIME()");

    e.HasOne<CourseSection>()
        .WithMany()
        .HasForeignKey(x => x.SectionID)
        .OnDelete(DeleteBehavior.Restrict);
});


        
        // =====================================================
        // 18. STUDENT ASSESSMENT MARKS
        // =====================================================

        b.Entity<StudentAssessmentMark>(e =>
        {
            e.ToTable("StudentAssessmentMarks", t =>
            {
                t.HasCheckConstraint(
                    "CK_StudentAssessmentMarks_Mark",
                    "[MarkObtained] >= 0");
            });

            e.HasKey(x => x.MarkID);

            e.HasIndex(x => new { x.AssessmentID, x.EnrollmentID })
                .IsUnique();

            e.Property(x => x.MarkObtained)
                .HasPrecision(6, 2);

            e.Property(x => x.RecordedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne<AssessmentComponent>()
                .WithMany()
                .HasForeignKey(x => x.AssessmentID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<Enrollment>()
                .WithMany()
                .HasForeignKey(x => x.EnrollmentID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<Instructor>()
                .WithMany()
                .HasForeignKey(x => x.RecordedByInstructorID)
                .OnDelete(DeleteBehavior.Restrict);
        });


      
        

 // =====================================================
 // 19. GRADE SCALES
 // =====================================================

 b.Entity<GradeScale>(e =>
 {
     e.ToTable("GradeScales");
     e.HasKey(x => x.GradeScaleID);

     e.Property(x => x.ScaleName)
         .HasMaxLength(100)
         .IsRequired();

     e.Property(x => x.Description)
         .HasMaxLength(500);

     e.Property(x => x.IsActive)
         .HasDefaultValue(true);

     e.Property(x => x.CreatedAt)
         .HasDefaultValueSql("SYSUTCDATETIME()");

     e.HasIndex(
             x => x.AcademicYearID,
             "IX_GradeScales_OneActiveGeneral")
         .IsUnique()
         .HasFilter("[IsActive] = 1 AND [AcademicYearID] IS NULL");

     e.HasIndex(
             x => x.AcademicYearID,
             "IX_GradeScales_OneActivePerAcademicYear")
         .IsUnique()
         .HasFilter("[IsActive] = 1 AND [AcademicYearID] IS NOT NULL");

     e.HasOne<AcademicYear>()
         .WithMany()
         .HasForeignKey(x => x.AcademicYearID)
         .OnDelete(DeleteBehavior.Restrict);
 });



        
        // =====================================================
        // 20. GRADE SCALE DETAILS
        // =====================================================

        b.Entity<GradeScaleDetail>(e =>
        {
            e.ToTable("GradeScaleDetails", t =>
            {
                t.HasCheckConstraint(
                    "CK_GradeScaleDetails_Min",
                    "[MinimumMark] >= 0 AND [MinimumMark] <= 100");

                t.HasCheckConstraint(
                    "CK_GradeScaleDetails_Max",
                    "[MaximumMark] >= [MinimumMark] AND [MaximumMark] <= 100");

                t.HasCheckConstraint(
                    "CK_GradeScaleDetails_Point",
                    "[GradePoint] >= 0 AND [GradePoint] <= 4");
            });

            e.HasKey(x => x.GradeScaleDetailID);

            e.HasIndex(x => new { x.GradeScaleID, x.LetterGrade })
                .IsUnique();

            e.Property(x => x.LetterGrade)
                .HasMaxLength(5)
                .IsRequired();

            e.Property(x => x.MinimumMark).HasPrecision(5, 2);
            e.Property(x => x.MaximumMark).HasPrecision(5, 2);
            e.Property(x => x.GradePoint).HasPrecision(3, 2);

            e.Property(x => x.IsPassing)
                .HasDefaultValue(false);

            e.HasOne<GradeScale>()
                .WithMany()
                .HasForeignKey(x => x.GradeScaleID)
                .OnDelete(DeleteBehavior.Restrict);
        });


        
        // =====================================================
        // 21. FINAL GRADES
        // =====================================================

        b.Entity<FinalGrade>(e =>
        {
            e.ToTable("FinalGrades", t =>
            {
                t.HasCheckConstraint(
                    "CK_FinalGrades_Mark",
                    "[FinalMark] >= 0 AND [FinalMark] <= 100");

                t.HasCheckConstraint(
                    "CK_FinalGrades_Status",
                    "[GradeStatus] IN ('Draft','Submitted','Approved','Rejected','Published')");
            });

            e.HasKey(x => x.FinalGradeID);

            e.HasIndex(x => x.EnrollmentID)
                .IsUnique();

            e.Property(x => x.FinalMark)
                .HasPrecision(5, 2);

            e.Property(x => x.GradeStatus)
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("Draft");

            e.HasOne(x => x.Enrollment)
                .WithMany()
                .HasForeignKey(x => x.EnrollmentID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<GradeScaleDetail>()
                .WithMany()
                .HasForeignKey(x => x.GradeScaleDetailID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.SubmittedByUserID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.ApprovedByUserID)
                .OnDelete(DeleteBehavior.Restrict);
        });


        
        // =====================================================
        // 22. AUDIT LOGS
        // =====================================================

        b.Entity<AuditLog>(e =>
        {
            e.ToTable("AuditLogs");
            e.HasKey(x => x.AuditLogID);

            e.Property(x => x.Action)
                .HasMaxLength(100)
                .IsRequired();

            e.Property(x => x.EntityName)
                .HasMaxLength(100)
                .IsRequired();

            e.Property(x => x.RecordID)
                .HasMaxLength(50);

            e.Property(x => x.Description)
                .HasMaxLength(1000);

            e.Property(x => x.IPAddress)
                .HasMaxLength(45);

            e.Property(x => x.ActionDate)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserID)
                .OnDelete(DeleteBehavior.Restrict);
        });


                // =====================================================
        // GLOBAL DATE/TIME PRECISION
        // All DateTime columns must use DATETIME2(0)
        // to match the approved logical database schema.
        // DateOnly columns remain SQL DATE.
        // =====================================================

        foreach (var entityType in b.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var propertyType =
                    Nullable.GetUnderlyingType(property.ClrType)
                    ?? property.ClrType;

                if (propertyType == typeof(DateTime))
                {
                    property.SetPrecision(0);
                }
            }
        }

    }
}
