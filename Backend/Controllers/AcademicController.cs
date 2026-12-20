
using System.Security.Claims;
using CourseManagement.Api.Data;
using CourseManagement.Api.Models;
using CourseManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseManagement.Api.Controllers;

[ApiController]
[Route("api/academic")]
[Authorize]
public class AcademicController(
    ApplicationDbContext db,
    IAcademicService academic,
    IAuditService audit) : ControllerBase
{
    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("student/me/profile")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MyProfile()
    {
        var result = await (
            from student in db.Students
            join program in db.Programs
                on student.ProgramID equals program.ProgramID
            join department in db.Departments
                on program.DepartmentID equals department.DepartmentID
            where student.UserID == UserId
            select new
            {
                Student = student,
                Program = program,
                Department = department
            }
        ).SingleOrDefaultAsync();

        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("student/me/enrollments")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MyEnrollments()
    {
        var student = await db.Students
            .SingleOrDefaultAsync(x => x.UserID == UserId);

        if (student == null)
            return NotFound();

        var rows = await (
            from enrollment in db.Enrollments
            join section in db.CourseSections
                on enrollment.SectionID equals section.SectionID
            join offering in db.CourseOfferings
                on section.OfferingID equals offering.OfferingID
            join course in db.Courses
                on offering.CourseID equals course.CourseID
            where enrollment.StudentID == student.StudentID
            select new
            {
                Enrollment = enrollment,
                Section = section,
                Offering = offering,
                Course = course
            }
        ).AsNoTracking().ToListAsync();

        return Ok(rows);
    }


[HttpGet("student/me/grades")]
[Authorize(Roles = "Student")]
public async Task<IActionResult> MyGrades()
{
    var student = await db.Students
        .SingleOrDefaultAsync(x => x.UserID == UserId);

    if (student == null)
        return NotFound("Student profile not found.");

    var grades = await (
        from enrollment in db.Enrollments
        join section in db.CourseSections
            on enrollment.SectionID equals section.SectionID
        join offering in db.CourseOfferings
            on section.OfferingID equals offering.OfferingID
        join course in db.Courses
            on offering.CourseID equals course.CourseID
        join finalGrade in db.FinalGrades
            on enrollment.EnrollmentID equals finalGrade.EnrollmentID
        join gradeDetail in db.GradeScaleDetails
            on finalGrade.GradeScaleDetailID
            equals (int?)gradeDetail.GradeScaleDetailID
            into gradeDetails
        from gradeDetail in gradeDetails.DefaultIfEmpty()
        where enrollment.StudentID == student.StudentID
              && finalGrade.GradeStatus == "Published"
        orderby course.CourseCode, enrollment.AttemptNumber
        select new
        {
            finalGrade.FinalGradeID,
            enrollment.EnrollmentID,
            enrollment.AttemptNumber,
            Course = new
            {
                course.CourseID,
                course.CourseCode,
                course.CourseTitle,
                course.CreditHours
            },
            finalGrade.FinalMark,
            LetterGrade = gradeDetail != null
                ? gradeDetail.LetterGrade
                : null,
            GradePoint = gradeDetail != null
                ? (decimal?)gradeDetail.GradePoint
                : null,
            IsPassing = gradeDetail != null
                ? (bool?)gradeDetail.IsPassing
                : null,
            finalGrade.GradeStatus,
            finalGrade.PublishedAt
        }
    )
    .AsNoTracking()
    .ToListAsync();

    return Ok(new
    {
        StudentID = student.StudentID,
        TotalPublishedGrades = grades.Count,
        Grades = grades
    });
}


    [HttpGet("student/me/gpa/{semesterId:int}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MyGpa(int semesterId)
    {
        var student = await db.Students
            .SingleOrDefaultAsync(x => x.UserID == UserId);

        if (student == null)
            return NotFound();

        return Ok(
            await academic.CalculateGpaAsync(student.StudentID, semesterId)
        );
    }

    [HttpGet("student/me/cgpa")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MyCgpa()
    {
        var student = await db.Students
            .SingleOrDefaultAsync(x => x.UserID == UserId);

        if (student == null)
            return NotFound();

        return Ok(
            await academic.CalculateCgpaAsync(student.StudentID)
        );
    }

    [HttpGet("sections/{sectionId:int}/roster")]
    [Authorize(Roles = "Instructor,Department Head,Administrator")]
    public async Task<IActionResult> Roster(int sectionId)
    {
        if (User.IsInRole("Instructor"))
        {
            var instructor = await db.Instructors
                .SingleAsync(x => x.UserID == UserId);

            var assigned = await db.InstructorAssignments.AnyAsync(
                x => x.SectionID == sectionId &&
                     x.InstructorID == instructor.InstructorID
            );

            if (!assigned)
                return Forbid();
        }

        if (User.IsInRole("Department Head"))
        {
            var department = await db.Departments
                .SingleAsync(x => x.HeadUserID == UserId);

            var belongsToDepartment = await (
                from section in db.CourseSections
                join offering in db.CourseOfferings
                    on section.OfferingID equals offering.OfferingID
                join course in db.Courses
                    on offering.CourseID equals course.CourseID
                where section.SectionID == sectionId &&
                      course.DepartmentID == department.DepartmentID
                select course.CourseID
            ).AnyAsync();

            if (!belongsToDepartment)
                return Forbid();
        }

        var rows = await db.Enrollments
            .Where(x =>
                x.SectionID == sectionId &&
                x.EnrollmentStatus == "Enrolled")
            .Include(x => x.Student)
            .AsNoTracking()
            .ToListAsync();

        return Ok(rows);
    }

    [HttpPost("sections/{sectionId:int}/enroll")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Enroll(int sectionId)
    {
        var student = await db.Students
            .SingleOrDefaultAsync(x => x.UserID == UserId);

        if (student == null || student.EnrollmentStatus != "Active")
            return BadRequest("Student record is not active.");

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable
            );

        var section = await db.CourseSections
            .SingleOrDefaultAsync(x => x.SectionID == sectionId);

        if (section == null || section.Status != "Open")
            return BadRequest("Section is not open.");

        var offering = await db.CourseOfferings
            .SingleOrDefaultAsync(x => x.OfferingID == section.OfferingID);

        if (offering == null)
            return BadRequest("Course offering was not found.");

        if (offering.Status != "Open" ||
            offering.ProgramID != student.ProgramID)
        {
            return BadRequest("Offering is not available for your program.");
        }

        var semester = await db.Semesters
            .SingleOrDefaultAsync(x => x.SemesterID == offering.SemesterID);

        if (semester == null)
            return BadRequest("Semester was not found.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (today < semester.RegistrationStartDate ||
            today > semester.RegistrationEndDate)
        {
            return BadRequest("Registration period is closed.");
        }

        // Check whether the student already enrolled in this course
        // during this semester.
       // Prevent duplicate active enrollment in the same semester.
// A previous failed attempt must not block a legitimate retake.
var alreadyEnrolled = await db.Enrollments.AnyAsync(x =>
    x.StudentID == student.StudentID &&
    x.SectionID == sectionId &&
    x.EnrollmentStatus == "Enrolled"
);

if (alreadyEnrolled)
{
    return Conflict("You are already enrolled in this section.");
}

if (alreadyEnrolled)
{
    return Conflict(
        "You are already actively enrolled in this section."
    );
}

        var enrolledCount = await db.Enrollments.CountAsync(x =>
            x.SectionID == sectionId &&
            x.EnrollmentStatus == "Enrolled"
        );

        if (enrolledCount >= section.Capacity)
            return Conflict("Section capacity has been reached.");

        // Check prerequisite courses.
        var prerequisites = await db.CoursePrerequisites
            .Where(x => x.CourseID == offering.CourseID)
            .Select(x => x.PrerequisiteCourseID)
            .ToListAsync();

        foreach (var prerequisiteCourseId in prerequisites)
        {
            var passed = await (
                from grade in db.FinalGrades
                join enrollment in db.Enrollments
                    on grade.EnrollmentID equals enrollment.EnrollmentID
                join prerequisiteSection in db.CourseSections
                    on enrollment.SectionID equals prerequisiteSection.SectionID
                join prerequisiteOffering in db.CourseOfferings
                    on prerequisiteSection.OfferingID equals prerequisiteOffering.OfferingID
                join gradeDetail in db.GradeScaleDetails
                    on grade.GradeScaleDetailID equals gradeDetail.GradeScaleDetailID
                where enrollment.StudentID == student.StudentID &&
                      prerequisiteOffering.CourseID == prerequisiteCourseId &&
                      grade.GradeStatus == "Published" &&
                      gradeDetail.IsPassing
                select grade.FinalGradeID
            ).AnyAsync();

            if (!passed)
            {
                return BadRequest(
                    $"Prerequisite course {prerequisiteCourseId} has not been passed."
                );
            }
        }

      
// Find all previous attempts for this student and course.
var previousAttempts = await (
    from enrollment in db.Enrollments
    join previousSection in db.CourseSections
        on enrollment.SectionID equals previousSection.SectionID
    join previousOffering in db.CourseOfferings
        on previousSection.OfferingID equals previousOffering.OfferingID
    where enrollment.StudentID == student.StudentID &&
          previousOffering.CourseID == offering.CourseID
    orderby enrollment.AttemptNumber descending,
            enrollment.EnrollmentID descending
    select new
    {
        enrollment.EnrollmentID,
        enrollment.AttemptNumber
    }
).ToListAsync();

// First attempt starts at 1.
byte nextAttemptNumber = 1;

if (previousAttempts.Count > 0)
{
    var latestAttempt = previousAttempts.First();

    var latestGrade = await (
        from grade in db.FinalGrades
        join detail in db.GradeScaleDetails
            on grade.GradeScaleDetailID equals detail.GradeScaleDetailID
        where grade.EnrollmentID == latestAttempt.EnrollmentID &&
              grade.GradeStatus == "Published"
        select new
        {
            detail.IsPassing
        }
    ).SingleOrDefaultAsync();

    if (latestGrade == null)
    {
        return BadRequest(
            "The previous attempt must have a published grade before retaking this course."
        );
    }

    if (latestGrade.IsPassing)
    {
        return BadRequest(
            "This course has already been passed. A retake is not permitted."
        );
    }

    if (latestAttempt.AttemptNumber == byte.MaxValue)
    {
        return BadRequest("Maximum attempt number has been reached.");
    }

    nextAttemptNumber = (byte)(latestAttempt.AttemptNumber + 1);
}

var enrollmentRecord = new Enrollment
{
    SectionID = sectionId,
    StudentID = student.StudentID,
    EnrollmentDate = DateTime.UtcNow,
    AttemptNumber = nextAttemptNumber,
    EnrollmentStatus = "Enrolled",
    CreatedByUserID = UserId
};



        db.Enrollments.Add(enrollmentRecord);

        if (enrolledCount + 1 >= section.Capacity)
            section.Status = "Full";

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        await audit.WriteAsync(
            User,
            "ENROLL",
            "Enrollments",
            enrollmentRecord.EnrollmentID.ToString(),
            "Student enrolled in section.",
            HttpContext
        );

        return Created(
            $"api/academic/enrollments/{enrollmentRecord.EnrollmentID}",
            enrollmentRecord
        );
    }

    
[HttpPost("enrollments/{enrollmentId:int}/calculate-grade")]
[Authorize(Roles = "Instructor,Administrator,Department Head")]
public async Task<IActionResult> CalculateGrade(int enrollmentId)
{
    var enrollment = await db.Enrollments
        .SingleOrDefaultAsync(x => x.EnrollmentID == enrollmentId);

    if (enrollment == null)
        return NotFound("Enrollment not found.");

    if (enrollment.EnrollmentStatus != "Enrolled")
        return BadRequest("Grades can only be calculated for currently enrolled students.");

    // Verify instructor assignment.
    if (User.IsInRole("Instructor"))
    {
        var instructor = await db.Instructors
            .SingleOrDefaultAsync(x => x.UserID == UserId);

        if (instructor == null)
            return Forbid();

        var assigned = await db.InstructorAssignments.AnyAsync(x =>
            x.SectionID == enrollment.SectionID &&
            x.InstructorID == instructor.InstructorID);

        if (!assigned)
            return Forbid();
    }

    // Department Heads can only calculate grades for their own department.
    if (User.IsInRole("Department Head"))
    {
        var department = await db.Departments
            .SingleOrDefaultAsync(x => x.HeadUserID == UserId);

        if (department == null)
            return Forbid();

        var belongsToDepartment = await (
            from section in db.CourseSections
            join offering in db.CourseOfferings
                on section.OfferingID equals offering.OfferingID
            join course in db.Courses
                on offering.CourseID equals course.CourseID
            where section.SectionID == enrollment.SectionID &&
                  course.DepartmentID == department.DepartmentID
            select course.CourseID
        ).AnyAsync();

        if (!belongsToDepartment)
            return Forbid();
    }

    // Load existing final grade before recalculation.
    var grade = await db.FinalGrades
        .SingleOrDefaultAsync(x => x.EnrollmentID == enrollmentId);

    // Never overwrite a grade already in the approval workflow.
    if (grade != null &&
        grade.GradeStatus is not ("Draft" or "Rejected"))
    {
        return Conflict(
            "Only draft or rejected grades can be recalculated. " +
            "This grade has already been submitted, approved, or published."
        );
    }

    var result = await academic.CalculateFinalGradeAsync(
        enrollment.SectionID,
        enrollmentId
    );

    if (grade == null)
    {
        grade = new FinalGrade
        {
            EnrollmentID = enrollmentId,
            GradeStatus = "Draft"
        };

        db.FinalGrades.Add(grade);
    }

    grade.FinalMark = result.FinalMark;

    grade.GradeScaleDetailID = await db.GradeScaleDetails
        .Where(x =>
            x.LetterGrade == result.LetterGrade &&
            x.GradePoint == result.GradePoint)
        .Select(x => (int?)x.GradeScaleDetailID)
        .FirstAsync();

    grade.GradeStatus = "Draft";
    grade.UpdatedAt = DateTime.UtcNow;

    await db.SaveChangesAsync();

    await audit.WriteAsync(
        User,
        "CALCULATE_GRADE",
        "FinalGrades",
        grade.FinalGradeID.ToString(),
        "Final grade calculated or recalculated.",
        HttpContext
    );

    return Ok(new
    {
        grade.FinalGradeID,
        grade.EnrollmentID,
        grade.FinalMark,
        result.LetterGrade,
        result.GradePoint,
        grade.GradeStatus,
        grade.UpdatedAt
    });
}

    [HttpPost("final-grades/{id:int}/submit")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> SubmitGrade(int id)
    {
        var instructor = await db.Instructors
            .SingleAsync(x => x.UserID == UserId);

        var grade = await db.FinalGrades
            .Include(x => x.Enrollment)
            .SingleOrDefaultAsync(x => x.FinalGradeID == id);

        if (grade == null)
            return NotFound();

        if (!await db.InstructorAssignments.AnyAsync(x =>
            x.SectionID == grade.Enrollment.SectionID &&
            x.InstructorID == instructor.InstructorID))
        {
            return Forbid();
        }

        if (grade.GradeStatus is not ("Draft" or "Rejected"))
            return BadRequest(
                "Only draft or rejected grades can be submitted."
            );

        grade.GradeStatus = "Submitted";
        grade.SubmittedByUserID = UserId;
        grade.SubmittedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        await audit.WriteAsync(
            User,
            "SUBMIT_GRADE",
            "FinalGrades",
            id.ToString(),
            "Grade submitted for review.",
            HttpContext
        );

        return Ok(grade);
    }

    [HttpPost("final-grades/{id:int}/approve")]
    [Authorize(Roles = "Administrator,Department Head")]
    public async Task<IActionResult> ApproveGrade(int id)
    {
        var grade = await db.FinalGrades
            .SingleOrDefaultAsync(x => x.FinalGradeID == id);

        if (grade == null)
            return NotFound();

        if (grade.GradeStatus != "Submitted")
            return BadRequest("Only submitted grades can be approved.");

        if (User.IsInRole("Department Head"))
        {
            var department = await db.Departments
                .SingleAsync(x => x.HeadUserID == UserId);

            var belongsToDepartment = await (
                from enrollment in db.Enrollments
                join section in db.CourseSections
                    on enrollment.SectionID equals section.SectionID
                join offering in db.CourseOfferings
                    on section.OfferingID equals offering.OfferingID
                join course in db.Courses
                    on offering.CourseID equals course.CourseID
                where enrollment.EnrollmentID == grade.EnrollmentID &&
                      course.DepartmentID == department.DepartmentID
                select course.CourseID
            ).AnyAsync();

            if (!belongsToDepartment)
                return Forbid();
        }

        grade.GradeStatus = "Approved";
        grade.ApprovedByUserID = UserId;
        grade.ApprovedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        await audit.WriteAsync(
            User,
            "APPROVE_GRADE",
            "FinalGrades",
            id.ToString(),
            "Grade approved.",
            HttpContext
        );

        return Ok(grade);
    }

    
[HttpPost("final-grades/{id:int}/publish")]
[Authorize(Roles = "Administrator,Department Head")]
public async Task<IActionResult> PublishGrade(int id)
{
    var grade = await db.FinalGrades
        .Include(x => x.Enrollment)
        .SingleOrDefaultAsync(x => x.FinalGradeID == id);

    if (grade == null)
        return NotFound("Final grade not found.");

    if (grade.GradeStatus != "Approved")
        return BadRequest("Only approved grades can be published.");

    // Department Heads can publish grades only within their own department.
    if (User.IsInRole("Department Head"))
    {
        var department = await db.Departments
            .SingleOrDefaultAsync(x => x.HeadUserID == UserId);

        if (department == null)
            return Forbid();

        var belongsToDepartment = await (
            from section in db.CourseSections
            join offering in db.CourseOfferings
                on section.OfferingID equals offering.OfferingID
            join course in db.Courses
                on offering.CourseID equals course.CourseID
            where section.SectionID == grade.Enrollment.SectionID &&
                  course.DepartmentID == department.DepartmentID
            select course.CourseID
        ).AnyAsync();

        if (!belongsToDepartment)
            return Forbid();
    }

    grade.GradeStatus = "Published";
    grade.PublishedAt = DateTime.UtcNow;

      // Complete the enrollment after publishing its final grade.
    grade.Enrollment.EnrollmentStatus = "Completed";

    await db.SaveChangesAsync();

    await audit.WriteAsync(
        User,
        "PUBLISH_GRADE",
        "FinalGrades",
        id.ToString(),
        "Grade published.",
        HttpContext
    );

    return Ok(new
    {
        grade.FinalGradeID,
        grade.EnrollmentID,
        grade.FinalMark,
        grade.GradeStatus,
        grade.PublishedAt
    });
}

}
