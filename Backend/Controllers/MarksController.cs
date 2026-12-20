
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CourseManagement.Api.Data;
using CourseManagement.Api.Models;
using CourseManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseManagement.Api.Controllers;

[ApiController]
[Route("api/marks")]
[Authorize(Roles = "Instructor")]
public class MarksController(
    ApplicationDbContext db,
    IAuditService audit) : ControllerBase
{
    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // =====================================================
    // POST: api/marks
    // Create or update a student's assessment mark.
    // =====================================================

    [HttpPost]
    public async Task<IActionResult> Upsert(
        [FromBody] MarkRequest request,
        CancellationToken ct)
    {
        // 1. Find instructor profile.
        var instructor = await db.Instructors
            .SingleOrDefaultAsync(
                x => x.UserID == UserId,
                ct
            );

        if (instructor == null)
            return Forbid();

        // 2. Find assessment.
        var assessment = await db.AssessmentComponents
            .SingleOrDefaultAsync(
                x => x.AssessmentID == request.AssessmentID,
                ct
            );

        if (assessment == null)
            return NotFound("Assessment not found.");

        // 3. Find enrollment.
        var enrollment = await db.Enrollments
            .SingleOrDefaultAsync(
                x => x.EnrollmentID == request.EnrollmentID,
                ct
            );

        if (enrollment == null)
            return NotFound("Student enrollment not found.");

        // 4. Ensure assessment and enrollment belong
        // to the same course section.
        if (assessment.SectionID != enrollment.SectionID)
        {
            return BadRequest(
                "Assessment and enrollment must belong to the same section."
            );
        }

        // 5. Only active enrollments can receive marks.
        if (enrollment.EnrollmentStatus != "Enrolled")
        {
            return BadRequest(
                "Marks can only be recorded for currently enrolled students."
            );
        }

        // 6. Verify instructor assignment.
        var assigned = await db.InstructorAssignments
            .AnyAsync(
                x => x.SectionID == assessment.SectionID &&
                     x.InstructorID == instructor.InstructorID,
                ct
            );

        if (!assigned)
            return Forbid();

        // 7. Validate mark range.
        if (request.MarkObtained < 0 ||
            request.MarkObtained > assessment.MaximumMark)
        {
            return BadRequest(
                $"Mark must be between 0 and {assessment.MaximumMark}."
            );
        }

        // 8. Prevent changes after grade submission,
        // approval, or publication.
        var finalGrade = await db.FinalGrades
            .SingleOrDefaultAsync(
                x => x.EnrollmentID == enrollment.EnrollmentID,
                ct
            );

        if (finalGrade != null &&
            finalGrade.GradeStatus is not ("Draft" or "Rejected"))
        {
            return Conflict(
                "Marks cannot be changed after the final grade has been submitted, approved, or published."
            );
        }

        // 9. Find an existing mark.
        var mark = await db.StudentAssessmentMarks
            .SingleOrDefaultAsync(
                x => x.AssessmentID == assessment.AssessmentID &&
                     x.EnrollmentID == enrollment.EnrollmentID,
                ct
            );

        var isNew = mark == null;

        if (isNew)
        {
            mark = new StudentAssessmentMark
            {
                AssessmentID = assessment.AssessmentID,
                EnrollmentID = enrollment.EnrollmentID,
                RecordedByInstructorID = instructor.InstructorID,
                MarkObtained = request.MarkObtained,
                RecordedAt = DateTime.UtcNow
            };

            db.StudentAssessmentMarks.Add(mark);
        }
        else
        {
            mark!.MarkObtained = request.MarkObtained;
            mark.RecordedByInstructorID = instructor.InstructorID;
            mark.UpdatedAt = DateTime.UtcNow;
        }

        // 10. Save mark.
        await db.SaveChangesAsync(ct);

        // 11. Record audit action.
        await audit.WriteAsync(
            User,
            isNew ? "CREATE_MARK" : "UPDATE_MARK",
            "StudentAssessmentMarks",
            mark!.MarkID.ToString(),
            $"{(isNew ? "Recorded" : "Updated")} mark for assessment {assessment.AssessmentName}.",
            HttpContext
        );

        return Ok(new
        {
            mark.MarkID,
            mark.AssessmentID,
            mark.EnrollmentID,
            assessment.AssessmentName,
            assessment.AssessmentType,
            mark.MarkObtained,
            assessment.MaximumMark,
            assessment.WeightPercentage,
            mark.RecordedByInstructorID,
            mark.RecordedAt,
            mark.UpdatedAt
        });
    }
}

// =====================================================
// REQUEST DTO
// =====================================================

public class MarkRequest
{
    [Range(1, int.MaxValue)]
    public int AssessmentID { get; set; }

    [Range(1, int.MaxValue)]
    public int EnrollmentID { get; set; }

    [Range(typeof(decimal), "0", "999999.99")]
    public decimal MarkObtained { get; set; }
}
