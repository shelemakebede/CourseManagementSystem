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
[Route("api/assessments")]
[Authorize(Roles = "Administrator,Instructor,Department Head")]
public class AssessmentsController(
    ApplicationDbContext db,
    IAuditService audit) : ControllerBase
{
    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static bool IsValidType(string type)
    {
        return type is "Midterm" or "Assignment" or "FinalExam";
    }

    private async Task<bool> CanManageSectionAsync(int sectionId)
    {
        var section = await (
            from s in db.CourseSections
            join o in db.CourseOfferings
                on s.OfferingID equals o.OfferingID
            join c in db.Courses
                on o.CourseID equals c.CourseID
            where s.SectionID == sectionId
            select new
            {
                s.SectionID,
                c.DepartmentID
            })
            .SingleOrDefaultAsync();

        if (section == null)
            return false;

        if (User.IsInRole("Administrator"))
            return true;

        if (User.IsInRole("Instructor"))
        {
            var instructor = await db.Instructors
                .SingleOrDefaultAsync(x => x.UserID == UserId);

            if (instructor == null)
                return false;

            return await db.InstructorAssignments.AnyAsync(x =>
                x.SectionID == sectionId &&
                x.InstructorID == instructor.InstructorID);
        }

        if (User.IsInRole("Department Head"))
        {
            return await db.Departments.AnyAsync(x =>
                x.DepartmentID == section.DepartmentID &&
                x.HeadUserID == UserId);
        }

        return false;
    }

    private async Task<bool> HasExistingMarksOrGradesAsync(
        AssessmentComponent assessment)
    {
        var hasMarks = await db.StudentAssessmentMarks
            .AnyAsync(x => x.AssessmentID == assessment.AssessmentID);

        if (hasMarks)
            return true;

        return await (
            from grade in db.FinalGrades
            join enrollment in db.Enrollments
                on grade.EnrollmentID equals enrollment.EnrollmentID
            where enrollment.SectionID == assessment.SectionID
            select grade.FinalGradeID
        ).AnyAsync();
    }

    // =====================================================
    // GET: api/assessments/sections/{sectionId}
    // =====================================================

    [HttpGet("sections/{sectionId:int}")]
    public async Task<IActionResult> GetSectionAssessments(int sectionId)
    {
        if (!await CanManageSectionAsync(sectionId))
            return Forbid();

        var sectionExists = await db.CourseSections
            .AnyAsync(x => x.SectionID == sectionId);

        if (!sectionExists)
            return NotFound("Course section not found.");

        var assessments = await db.AssessmentComponents
            .Where(x => x.SectionID == sectionId)
            .OrderBy(x => x.DisplayOrder)
            .AsNoTracking()
            .ToListAsync();

        return Ok(assessments);
    }

    // =====================================================
    // GET: api/assessments/{id}
    // =====================================================

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAssessment(int id)
    {
        var assessment = await db.AssessmentComponents
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.AssessmentID == id);

        if (assessment == null)
            return NotFound("Assessment not found.");

        if (!await CanManageSectionAsync(assessment.SectionID))
            return Forbid();

        return Ok(assessment);
    }

    // =====================================================
    // POST: api/assessments/sections/{sectionId}
    // =====================================================

    [HttpPost("sections/{sectionId:int}")]
    public async Task<IActionResult> CreateAssessment(
        int sectionId,
        [FromBody] AssessmentRequest request)
    {
        if (!await CanManageSectionAsync(sectionId))
            return Forbid();

        if (!IsValidType(request.AssessmentType))
            return BadRequest(
                "AssessmentType must be Midterm, Assignment, or FinalExam.");

        if (request.MaximumMark <= 0)
            return BadRequest("MaximumMark must be greater than zero.");

        if (request.WeightPercentage <= 0 ||
            request.WeightPercentage > 100)
        {
            return BadRequest(
                "WeightPercentage must be greater than zero and at most 100.");
        }

        if (request.DisplayOrder < 1 || request.DisplayOrder > 255)
            return BadRequest("DisplayOrder must be between 1 and 255.");

        var name = request.AssessmentName.Trim();

        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            return BadRequest(
                "AssessmentName is required and cannot exceed 100 characters.");

        var duplicate = await db.AssessmentComponents.AnyAsync(x =>
            x.SectionID == sectionId &&
            x.AssessmentName == name);

        if (duplicate)
            return Conflict(
                "An assessment with this name already exists in this section.");

        var assessment = new AssessmentComponent
        {
            SectionID = sectionId,
            AssessmentName = name,
            AssessmentType = request.AssessmentType,
            MaximumMark = request.MaximumMark,
            WeightPercentage = request.WeightPercentage,
            DisplayOrder = (byte)request.DisplayOrder,
            CreatedAt = DateTime.UtcNow
        };

        db.AssessmentComponents.Add(assessment);
        await db.SaveChangesAsync();

        await audit.WriteAsync(
            User,
            "CREATE_ASSESSMENT",
            "AssessmentComponents",
            assessment.AssessmentID.ToString(),
            $"Created {assessment.AssessmentType} assessment: {assessment.AssessmentName}.",
            HttpContext);

        return CreatedAtAction(
            nameof(GetAssessment),
            new { id = assessment.AssessmentID },
            assessment);
    }

    // =====================================================
    // PUT: api/assessments/{id}
    // =====================================================

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAssessment(
        int id,
        [FromBody] AssessmentRequest request)
    {
        var assessment = await db.AssessmentComponents
            .SingleOrDefaultAsync(x => x.AssessmentID == id);

        if (assessment == null)
            return NotFound("Assessment not found.");

        if (!await CanManageSectionAsync(assessment.SectionID))
            return Forbid();

        if (await HasExistingMarksOrGradesAsync(assessment))
        {
            return Conflict(
                "This assessment cannot be modified because marks or final-grade records already exist for its section.");
        }

        if (!IsValidType(request.AssessmentType))
            return BadRequest(
                "AssessmentType must be Midterm, Assignment, or FinalExam.");

        if (request.MaximumMark <= 0)
            return BadRequest("MaximumMark must be greater than zero.");

        if (request.WeightPercentage <= 0 ||
            request.WeightPercentage > 100)
        {
            return BadRequest(
                "WeightPercentage must be greater than zero and at most 100.");
        }

        if (request.DisplayOrder < 1 || request.DisplayOrder > 255)
            return BadRequest("DisplayOrder must be between 1 and 255.");

        var name = request.AssessmentName.Trim();

        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            return BadRequest(
                "AssessmentName is required and cannot exceed 100 characters.");

        var duplicate = await db.AssessmentComponents.AnyAsync(x =>
            x.SectionID == assessment.SectionID &&
            x.AssessmentName == name &&
            x.AssessmentID != id);

        if (duplicate)
            return Conflict(
                "Another assessment already uses this name in this section.");

        assessment.AssessmentName = name;
        assessment.AssessmentType = request.AssessmentType;
        assessment.MaximumMark = request.MaximumMark;
        assessment.WeightPercentage = request.WeightPercentage;
        assessment.DisplayOrder = (byte)request.DisplayOrder;

        await db.SaveChangesAsync();

        await audit.WriteAsync(
            User,
            "UPDATE_ASSESSMENT",
            "AssessmentComponents",
            id.ToString(),
            $"Updated assessment: {assessment.AssessmentName}.",
            HttpContext);

        return Ok(assessment);
    }

    // =====================================================
    // DELETE: api/assessments/{id}
    // =====================================================

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAssessment(int id)
    {
        var assessment = await db.AssessmentComponents
            .SingleOrDefaultAsync(x => x.AssessmentID == id);

        if (assessment == null)
            return NotFound("Assessment not found.");

        if (!await CanManageSectionAsync(assessment.SectionID))
            return Forbid();

        if (await HasExistingMarksOrGradesAsync(assessment))
        {
            return Conflict(
                "This assessment cannot be deleted because marks or final-grade records already exist for its section.");
        }

        db.AssessmentComponents.Remove(assessment);
        await db.SaveChangesAsync();

        await audit.WriteAsync(
            User,
            "DELETE_ASSESSMENT",
            "AssessmentComponents",
            id.ToString(),
            $"Deleted assessment: {assessment.AssessmentName}.",
            HttpContext);

        return Ok(new
        {
            message = "Assessment deleted successfully.",
            assessmentId = id
        });
    }
}

// =====================================================
// REQUEST DTO
// =====================================================

public class AssessmentRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string AssessmentName { get; set; } = string.Empty;

    [Required]
    public string AssessmentType { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999.99")]
    public decimal MaximumMark { get; set; }

    [Range(typeof(decimal), "0.01", "100")]
    public decimal WeightPercentage { get; set; }

    [Range(1, 255)]
    public int DisplayOrder { get; set; } = 1;
}
