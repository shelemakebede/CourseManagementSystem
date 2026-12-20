using System.Security.Claims;
using CourseManagement.Api.Data;
using CourseManagement.Api.DTOs;
using CourseManagement.Api.Models;
using CourseManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseManagement.Api.Controllers;

[ApiController]
[Route("api/admin/reference")]
[Authorize(Roles = "Administrator")]
public class ReferenceDataController(
    ApplicationDbContext db,
    IAuditService audit) : ControllerBase
{
    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); 
 [HttpGet("departments")] public async Task<IActionResult> Departments()=>Ok(await db.Departments.AsNoTracking().ToListAsync());
 [HttpGet("programs")] public async Task<IActionResult> Programs()=>Ok(await db.Programs.AsNoTracking().ToListAsync());
 [HttpGet("academic-years")] public async Task<IActionResult> AcademicYears()=>Ok(await db.AcademicYears.AsNoTracking().ToListAsync());
 [HttpGet("semesters")] public async Task<IActionResult> Semesters()=>Ok(await db.Semesters.AsNoTracking().ToListAsync());
 [HttpGet("courses")] public async Task<IActionResult> Courses()=>Ok(await db.Courses.AsNoTracking().ToListAsync());

// ==========================================
// CURRICULUM MANAGEMENT
// ==========================================

// GET: api/admin/reference/curricula
[HttpGet("curricula")]
public async Task<IActionResult> Curricula()
{
    var curricula = await db.Curricula
        .AsNoTracking()
        .ToListAsync();

    return Ok(curricula);
}

// GET: api/admin/reference/curricula/{id}
[HttpGet("curricula/{id:int}")]
public async Task<IActionResult> GetCurriculum(int id)
{
    var curriculum = await db.Curricula
        .AsNoTracking()
        .FirstOrDefaultAsync(c => c.CurriculumID == id);

    if (curriculum == null)
        return NotFound("Curriculum not found.");

    return Ok(curriculum);
}

// POST: api/admin/reference/curricula
[HttpPost("curricula")]
public async Task<IActionResult> CreateCurriculum(Curriculum x)
{
    // Validate program
    if (x.ProgramID <= 0)
        return BadRequest("A valid ProgramID is required.");

    var programExists = await db.Programs
        .AnyAsync(p => p.ProgramID == x.ProgramID);

    if (!programExists)
        return BadRequest("The specified program does not exist.");

    // Validate version code
    if (string.IsNullOrWhiteSpace(x.VersionCode))
        return BadRequest("VersionCode is required.");

    x.VersionCode = x.VersionCode.Trim();

    if (x.VersionCode.Length > 30)
        return BadRequest("VersionCode cannot exceed 30 characters.");

    // Validate description
    x.Description = string.IsNullOrWhiteSpace(x.Description)
        ? null
        : x.Description.Trim();

    if (x.Description?.Length > 500)
        return BadRequest("Description cannot exceed 500 characters.");

    // Validate effective starting academic year
    var startYear = await db.AcademicYears
        .FirstOrDefaultAsync(a =>
            a.AcademicYearID == x.EffectiveFromAcademicYearID);

    if (startYear == null)
        return BadRequest("The starting academic year does not exist.");

    // Validate optional ending academic year
    if (x.EffectiveToAcademicYearID.HasValue)
    {
        var endYear = await db.AcademicYears
            .FirstOrDefaultAsync(a =>
                a.AcademicYearID == x.EffectiveToAcademicYearID.Value);

        if (endYear == null)
            return BadRequest("The ending academic year does not exist.");

        if (endYear.StartDate <= startYear.StartDate)
            return BadRequest(
                "The ending academic year must be after the starting academic year.");
    }

    // Prevent duplicate curriculum versions for the same program
    var duplicate = await db.Curricula.AnyAsync(c =>
        c.ProgramID == x.ProgramID &&
        c.VersionCode == x.VersionCode);

    if (duplicate)
        return Conflict(
            "This curriculum version already exists for the selected program.");

    // Set system-controlled values
    x.CurriculumID = 0;

    db.Curricula.Add(x);

    await db.SaveChangesAsync();

    return Created(
        $"api/admin/reference/curricula/{x.CurriculumID}",
        x);
}

// PUT: api/admin/reference/curricula/{id}
[HttpPut("curricula/{id:int}")]
public async Task<IActionResult> UpdateCurriculum(int id, Curriculum x)
{
    var curriculum = await db.Curricula
        .FirstOrDefaultAsync(c => c.CurriculumID == id);

    if (curriculum == null)
        return NotFound("Curriculum not found.");

    // Validate program
    if (x.ProgramID <= 0)
        return BadRequest("A valid ProgramID is required.");

    var programExists = await db.Programs
        .AnyAsync(p => p.ProgramID == x.ProgramID);

    if (!programExists)
        return BadRequest("The specified program does not exist.");

    // Validate version code
    if (string.IsNullOrWhiteSpace(x.VersionCode))
        return BadRequest("VersionCode is required.");

    x.VersionCode = x.VersionCode.Trim();

    if (x.VersionCode.Length > 30)
        return BadRequest("VersionCode cannot exceed 30 characters.");

    // Validate description
    x.Description = string.IsNullOrWhiteSpace(x.Description)
        ? null
        : x.Description.Trim();

    if (x.Description?.Length > 500)
        return BadRequest("Description cannot exceed 500 characters.");

    // Validate starting academic year
    var startYear = await db.AcademicYears
        .FirstOrDefaultAsync(a =>
            a.AcademicYearID == x.EffectiveFromAcademicYearID);

    if (startYear == null)
        return BadRequest("The starting academic year does not exist.");

    // Validate ending academic year
    if (x.EffectiveToAcademicYearID.HasValue)
    {
        var endYear = await db.AcademicYears
            .FirstOrDefaultAsync(a =>
                a.AcademicYearID == x.EffectiveToAcademicYearID.Value);

        if (endYear == null)
            return BadRequest("The ending academic year does not exist.");

        if (endYear.StartDate <= startYear.StartDate)
            return BadRequest(
                "The ending academic year must be after the starting academic year.");
    }

    // Prevent duplicate versions
    var duplicate = await db.Curricula.AnyAsync(c =>
        c.CurriculumID != id &&
        c.ProgramID == x.ProgramID &&
        c.VersionCode == x.VersionCode);

    if (duplicate)
        return Conflict(
            "This curriculum version already exists for the selected program.");

    // Update existing record
    curriculum.ProgramID = x.ProgramID;
    curriculum.EffectiveFromAcademicYearID = x.EffectiveFromAcademicYearID;
    curriculum.EffectiveToAcademicYearID = x.EffectiveToAcademicYearID;
    curriculum.VersionCode = x.VersionCode;
    curriculum.Description = x.Description;
    curriculum.IsActive = x.IsActive;

    await db.SaveChangesAsync();

    return Ok(curriculum);
}

 [HttpGet("grade-scales")] public async Task<IActionResult> GradeScales(){var scales=await db.GradeScales.AsNoTracking().ToListAsync();var details=await db.GradeScaleDetails.AsNoTracking().ToListAsync();return Ok(scales.Select(s=>new{s.GradeScaleID,s.AcademicYearID,s.ScaleName,s.Description,s.IsActive,Details=details.Where(d=>d.GradeScaleID==s.GradeScaleID)}));}
 [HttpPost("departments")] public async Task<IActionResult> CreateDepartment(Department x){x.DepartmentID=0;x.CreatedAt=DateTime.UtcNow;db.Departments.Add(x);await db.SaveChangesAsync();return Created($"api/admin/reference/departments/{x.DepartmentID}",x);}
 [HttpPost("programs")] public async Task<IActionResult> CreateProgram(CourseManagement.Api.Models.Program x){x.ProgramID=0;db.Programs.Add(x);await db.SaveChangesAsync();return Ok(x);}
 [HttpPost("academic-years")] public async Task<IActionResult> CreateAcademicYear(AcademicYear x){x.AcademicYearID=0;if(x.EndDate<=x.StartDate)return BadRequest("End date must be after start date.");db.AcademicYears.Add(x);await db.SaveChangesAsync();return Ok(x);}

[HttpPost("semesters")]
public async Task<IActionResult> CreateSemester(Semester x)
{
    x.SemesterID = 0;

    // Validate semester name
    if (x.SemesterName != "Semester 1" &&
        x.SemesterName != "Semester 2")
    {
        return BadRequest("Semester name must be Semester 1 or Semester 2.");
    }

    // Validate academic year
    var academicYear = await db.AcademicYears
        .FindAsync(x.AcademicYearID);

    if (academicYear == null)
    {
        return BadRequest("The specified academic year does not exist.");
    }

    // Validate semester dates
    if (x.StartDate >= x.EndDate)
    {
        return BadRequest("Semester end date must be after start date.");
    }

    if (x.StartDate < academicYear.StartDate ||
        x.EndDate > academicYear.EndDate)
    {
        return BadRequest("Semester dates must fall within the academic year.");
    }

    // Validate registration dates
    if (x.RegistrationStartDate > x.RegistrationEndDate)
    {
        return BadRequest("Registration end date must be after registration start date.");
    }

    if (x.RegistrationStartDate < x.StartDate ||
        x.RegistrationEndDate > x.EndDate)
    {
        return BadRequest("Registration dates must fall within the semester.");
    }

    // Prevent duplicate semesters
    bool alreadyExists = await db.Semesters.AnyAsync(s =>
        s.AcademicYearID == x.AcademicYearID &&
        s.SemesterName == x.SemesterName);

    if (alreadyExists)
    {
        return Conflict("This semester already exists for the academic year.");
    }

    db.Semesters.Add(x);

    await db.SaveChangesAsync();

    return Created(
        $"api/admin/reference/semesters/{x.SemesterID}",
        x
    );
}


[HttpPut("semesters/{id:int}")]
public async Task<IActionResult> UpdateSemester(int id, Semester x)
{
    var existing = await db.Semesters.FindAsync(id);

    if (existing == null)
    {
        return NotFound("Semester not found.");
    }

    if (x.SemesterName != "Semester 1" &&
        x.SemesterName != "Semester 2")
    {
        return BadRequest("Semester name must be Semester 1 or Semester 2.");
    }

    var academicYear = await db.AcademicYears
        .FindAsync(x.AcademicYearID);

    if (academicYear == null)
    {
        return BadRequest("The specified academic year does not exist.");
    }

    if (x.StartDate >= x.EndDate)
    {
        return BadRequest("Semester end date must be after start date.");
    }

    if (x.StartDate < academicYear.StartDate ||
        x.EndDate > academicYear.EndDate)
    {
        return BadRequest("Semester dates must fall within the academic year.");
    }

    if (x.RegistrationStartDate > x.RegistrationEndDate)
    {
        return BadRequest("Registration end date must be after registration start date.");
    }

    if (x.RegistrationStartDate < x.StartDate ||
        x.RegistrationEndDate > x.EndDate)
    {
        return BadRequest("Registration dates must fall within the semester.");
    }

    bool alreadyExists = await db.Semesters.AnyAsync(s =>
        s.AcademicYearID == x.AcademicYearID &&
        s.SemesterName == x.SemesterName &&
        s.SemesterID != id);

    if (alreadyExists)
    {
        return Conflict("This semester already exists for the academic year.");
    }

    existing.AcademicYearID = x.AcademicYearID;
    existing.SemesterName = x.SemesterName;
    existing.StartDate = x.StartDate;
    existing.EndDate = x.EndDate;
    existing.RegistrationStartDate = x.RegistrationStartDate;
    existing.RegistrationEndDate = x.RegistrationEndDate;
    existing.Status = x.Status;

    await db.SaveChangesAsync();

    return Ok(existing);
}

[HttpPost("courses")]
public async Task<IActionResult> CreateCourse(Course x)
{
    // Validate required fields
    if (x.DepartmentID <= 0)
        return BadRequest("A valid DepartmentID is required.");

    if (string.IsNullOrWhiteSpace(x.CourseCode))
        return BadRequest("CourseCode is required.");

    if (string.IsNullOrWhiteSpace(x.CourseTitle))
        return BadRequest("CourseTitle is required.");

    // Validate field lengths
    if (x.CourseCode.Trim().Length > 20)
        return BadRequest("CourseCode cannot exceed 20 characters.");

    if (x.CourseTitle.Trim().Length > 150)
        return BadRequest("CourseTitle cannot exceed 150 characters.");

    if (x.Description?.Length > 1000)
        return BadRequest("Description cannot exceed 1000 characters.");

    // Validate credit hours
    if (x.CreditHours <= 0 || x.CreditHours > 999.9m)
        return BadRequest("CreditHours must be greater than 0 and within the supported range.");

    if (decimal.Round(x.CreditHours, 1) != x.CreditHours)
        return BadRequest("CreditHours can have only one decimal place.");

    // Validate course level
    if (x.CourseLevel.HasValue &&
        (x.CourseLevel.Value < 1 || x.CourseLevel.Value > 6))
    {
        return BadRequest("CourseLevel must be between 1 and 6.");
    }

    // Validate category
    var category = x.CourseCategory?.Trim();

    if (category != "Core" && category != "Elective")
        return BadRequest("CourseCategory must be Core or Elective.");

    // Check whether department exists
    var departmentExists = await db.Departments
        .AnyAsync(d => d.DepartmentID == x.DepartmentID);

    if (!departmentExists)
        return BadRequest("The specified department does not exist.");

    // Normalize values
    x.CourseCode = x.CourseCode.Trim();
    x.CourseTitle = x.CourseTitle.Trim();
    x.CourseCategory = category;
    x.Description = string.IsNullOrWhiteSpace(x.Description)
        ? null
        : x.Description.Trim();

    // Prevent duplicate course codes
    var courseExists = await db.Courses
        .AnyAsync(c => c.CourseCode == x.CourseCode);

    if (courseExists)
        return Conflict("A course with this CourseCode already exists.");

    // Set system-controlled values
    x.CourseID = 0;
    x.IsActive = true;
    x.CreatedAt = DateTime.UtcNow;

    db.Courses.Add(x);
    await db.SaveChangesAsync();

    return Ok(x);
}
// ==========================================
// CURRICULUM COURSE MANAGEMENT
// ==========================================

// GET: api/admin/reference/curriculum-courses
[HttpGet("curriculum-courses")]
public async Task<IActionResult> CurriculumCourses()
{
    var courses = await db.CurriculumCourses
        .AsNoTracking()
        .ToListAsync();

    return Ok(courses);
}

// GET: api/admin/reference/curriculum-courses/{id}
[HttpGet("curriculum-courses/{id:int}")]
public async Task<IActionResult> GetCurriculumCourse(int id)
{
    var item = await db.CurriculumCourses
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.CurriculumCourseID == id);

    if (item == null)
        return NotFound("Curriculum course not found.");

    return Ok(item);
}

// POST: api/admin/reference/curriculum-courses
[HttpPost("curriculum-courses")]
public async Task<IActionResult> CreateCurriculumCourse(CurriculumCourse x)
{
    // Validate curriculum
    var curriculumExists = await db.Curricula
        .AnyAsync(c => c.CurriculumID == x.CurriculumID);

    if (!curriculumExists)
        return BadRequest("The specified curriculum does not exist.");

    // Validate course
    var courseExists = await db.Courses
        .AnyAsync(c => c.CourseID == x.CourseID);

    if (!courseExists)
        return BadRequest("The specified course does not exist.");

    // Validate study year
    if (x.StudyYear < 1 || x.StudyYear > 6)
        return BadRequest("StudyYear must be between 1 and 6.");

    // Validate semester
    if (x.RecommendedSemester != 1 &&
        x.RecommendedSemester != 2)
        return BadRequest("RecommendedSemester must be 1 or 2.");

    // Validate course type
    x.CourseType = x.CourseType?.Trim() ?? string.Empty;

    if (x.CourseType != "Core" &&
        x.CourseType != "Elective")
        return BadRequest("CourseType must be Core or Elective.");

    // Prevent duplicate course in the same curriculum
    var duplicate = await db.CurriculumCourses.AnyAsync(c =>
        c.CurriculumID == x.CurriculumID &&
        c.CourseID == x.CourseID);

    if (duplicate)
        return Conflict(
            "This course already belongs to the selected curriculum.");

    x.CurriculumCourseID = 0;

    db.CurriculumCourses.Add(x);

    await db.SaveChangesAsync();

    return Created(
        $"api/admin/reference/curriculum-courses/{x.CurriculumCourseID}",
        x);
}

// DELETE: api/admin/reference/curriculum-courses/{id}
[HttpDelete("curriculum-courses/{id:int}")]
public async Task<IActionResult> DeleteCurriculumCourse(int id)
{
    var item = await db.CurriculumCourses
        .FirstOrDefaultAsync(x => x.CurriculumCourseID == id);

    if (item == null)
        return NotFound("Curriculum course not found.");

    db.CurriculumCourses.Remove(item);

    await db.SaveChangesAsync();

    return NoContent();
}
 [HttpPost("grade-scales")] public async Task<IActionResult> CreateGradeScale(GradeScale x){x.GradeScaleID=0;x.CreatedAt=DateTime.UtcNow;db.GradeScales.Add(x);await db.SaveChangesAsync();return Ok(x);}
 [HttpPost("grade-scales/{id:int}/details")] public async Task<IActionResult> AddGradeDetails(int id,List<GradeScaleDetail> details){if(!await db.GradeScales.AnyAsync(x=>x.GradeScaleID==id))return NotFound();if(details.Count==0||details.Any(x=>x.MinimumMark<0||x.MaximumMark<x.MinimumMark||x.MaximumMark>100||x.GradePoint<0||x.GradePoint>4)||details.Sum(x=>x.MaximumMark-x.MinimumMark+0.01m)<0)return BadRequest("Invalid grade ranges.");foreach(var d in details){d.GradeScaleDetailID=0;d.GradeScaleID=id;}db.GradeScaleDetails.AddRange(details);await db.SaveChangesAsync();return Ok(details);}

    // ==========================================
    // COURSE PREREQUISITE MANAGEMENT
    // ==========================================

    // GET: api/admin/reference/course-prerequisites
    [HttpGet("course-prerequisites")]
    public async Task<IActionResult> CoursePrerequisites()
    {
        var prerequisites = await db.CoursePrerequisites
            .AsNoTracking()
            .ToListAsync();

        return Ok(prerequisites);
    }

    // GET: api/admin/reference/course-prerequisites/{id}
    [HttpGet("course-prerequisites/{id:int}")]
    public async Task<IActionResult> GetCoursePrerequisite(int id)
    {
        var prerequisite = await db.CoursePrerequisites
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.CoursePrerequisiteID == id);

        if (prerequisite == null)
            return NotFound("Course prerequisite not found.");

        return Ok(prerequisite);
    }

    // POST: api/admin/reference/course-prerequisites
    [HttpPost("course-prerequisites")]
    public async Task<IActionResult> CreateCoursePrerequisite(
        CoursePrerequisite x)
    {
        // Validate course IDs
        if (x.CourseID <= 0 || x.PrerequisiteCourseID <= 0)
            return BadRequest("Valid CourseID and PrerequisiteCourseID are required.");

        // Prevent a course from being its own prerequisite
        if (x.CourseID == x.PrerequisiteCourseID)
            return BadRequest("A course cannot be its own prerequisite.");

        // Check whether the main course exists
        var courseExists = await db.Courses
            .AnyAsync(c => c.CourseID == x.CourseID);

        if (!courseExists)
            return BadRequest("The specified course does not exist.");

        // Check whether the prerequisite course exists
        var prerequisiteExists = await db.Courses
            .AnyAsync(c => c.CourseID == x.PrerequisiteCourseID);

        if (!prerequisiteExists)
            return BadRequest("The specified prerequisite course does not exist.");

        // Prevent duplicate prerequisite relationships
        var duplicate = await db.CoursePrerequisites.AnyAsync(p =>
            p.CourseID == x.CourseID &&
            p.PrerequisiteCourseID == x.PrerequisiteCourseID);

        if (duplicate)
            return Conflict("This prerequisite relationship already exists.");

        // Load existing prerequisite relationships
        var relationships = await db.CoursePrerequisites
            .AsNoTracking()
            .Select(p => new
            {
                p.CourseID,
                p.PrerequisiteCourseID
            })
            .ToListAsync();

        // Check whether adding this relationship creates a cycle.
        // A cycle exists if the proposed prerequisite already depends,
        // directly or indirectly, on the main course.
        var visited = new HashSet<int>();
        var stack = new Stack<int>();

        stack.Push(x.PrerequisiteCourseID);

        while (stack.Count > 0)
        {
            var currentCourseID = stack.Pop();

            if (currentCourseID == x.CourseID)
            {
                return BadRequest(
                    "This prerequisite would create a circular dependency.");
            }

            if (!visited.Add(currentCourseID))
                continue;

            var nextCourses = relationships
                .Where(p => p.CourseID == currentCourseID)
                .Select(p => p.PrerequisiteCourseID);

            foreach (var nextCourseID in nextCourses)
            {
                if (!visited.Contains(nextCourseID))
                    stack.Push(nextCourseID);
            }
        }

        // Save relationship
        x.CoursePrerequisiteID = 0;

        db.CoursePrerequisites.Add(x);

        await db.SaveChangesAsync();

        return Created(
            $"api/admin/reference/course-prerequisites/{x.CoursePrerequisiteID}",
            x);
    }

    // DELETE: api/admin/reference/course-prerequisites/{id}
    [HttpDelete("course-prerequisites/{id:int}")]
    public async Task<IActionResult> DeleteCoursePrerequisite(int id)
    {
        var prerequisite = await db.CoursePrerequisites
            .FirstOrDefaultAsync(x =>
                x.CoursePrerequisiteID == id);

        if (prerequisite == null)
            return NotFound("Course prerequisite not found.");

        db.CoursePrerequisites.Remove(prerequisite);

        await db.SaveChangesAsync();

        return NoContent();
    }


    // ==========================================
    // COURSE OFFERING MANAGEMENT
    // ==========================================

    // GET: api/admin/reference/course-offerings
    [HttpGet("course-offerings")]
    public async Task<IActionResult> CourseOfferings()
    {
        var offerings = await db.CourseOfferings
            .AsNoTracking()
            .ToListAsync();

        return Ok(offerings);
    }

    // GET: api/admin/reference/course-offerings/{id}
    [HttpGet("course-offerings/{id:int}")]
    public async Task<IActionResult> GetCourseOffering(int id)
    {
        var offering = await db.CourseOfferings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.OfferingID == id);

        if (offering == null)
            return NotFound("Course offering not found.");

        return Ok(offering);
    }

    // POST: api/admin/reference/course-offerings
    [HttpPost("course-offerings")]
    public async Task<IActionResult> CreateCourseOffering(CourseOffering x)
    {
        // Validate course
        if (!await db.Courses.AnyAsync(c => c.CourseID == x.CourseID))
            return BadRequest("The specified course does not exist.");

        // Validate semester
        var semester = await db.Semesters
            .FirstOrDefaultAsync(s => s.SemesterID == x.SemesterID);

        if (semester == null)
            return BadRequest("The specified semester does not exist.");

        // Validate program
        if (!await db.Programs.AnyAsync(p => p.ProgramID == x.ProgramID))
            return BadRequest("The specified program does not exist.");

        // Validate status
        x.Status = x.Status?.Trim() ?? string.Empty;

        var allowedStatuses = new[] { "Planned", "Open", "Closed", "Cancelled" };

        if (!allowedStatuses.Contains(x.Status))
            return BadRequest(
                "Status must be Planned, Open, Closed, or Cancelled.");

        // Prevent duplicate course offerings for the same semester and program
        var duplicate = await db.CourseOfferings.AnyAsync(o =>
            o.CourseID == x.CourseID &&
            o.SemesterID == x.SemesterID &&
            o.ProgramID == x.ProgramID);

        if (duplicate)
            return Conflict(
                "This course is already offered for this program and semester.");

        // Set system-controlled values
        x.OfferingID = 0;
        x.CreatedAt = DateTime.UtcNow;

        db.CourseOfferings.Add(x);

        await db.SaveChangesAsync();

        return Created(
            $"api/admin/reference/course-offerings/{x.OfferingID}",
            x);
    }

    // PUT: api/admin/reference/course-offerings/{id}
    [HttpPut("course-offerings/{id:int}")]
    public async Task<IActionResult> UpdateCourseOffering(
        int id,
        CourseOffering x)
    {
        var offering = await db.CourseOfferings
            .FirstOrDefaultAsync(o => o.OfferingID == id);

        if (offering == null)
            return NotFound("Course offering not found.");

        if (!await db.Courses.AnyAsync(c => c.CourseID == x.CourseID))
            return BadRequest("The specified course does not exist.");

        if (!await db.Semesters.AnyAsync(s => s.SemesterID == x.SemesterID))
            return BadRequest("The specified semester does not exist.");

        if (!await db.Programs.AnyAsync(p => p.ProgramID == x.ProgramID))
            return BadRequest("The specified program does not exist.");

        x.Status = x.Status?.Trim() ?? string.Empty;

        var allowedStatuses = new[] { "Planned", "Open", "Closed", "Cancelled" };

        if (!allowedStatuses.Contains(x.Status))
            return BadRequest(
                "Status must be Planned, Open, Closed, or Cancelled.");

        var duplicate = await db.CourseOfferings.AnyAsync(o =>
            o.OfferingID != id &&
            o.CourseID == x.CourseID &&
            o.SemesterID == x.SemesterID &&
            o.ProgramID == x.ProgramID);

        if (duplicate)
            return Conflict(
                "This course is already offered for this program and semester.");

        offering.CourseID = x.CourseID;
        offering.SemesterID = x.SemesterID;
        offering.ProgramID = x.ProgramID;
        offering.Status = x.Status;

        await db.SaveChangesAsync();

        return Ok(offering);
    }


    // ==========================================
    // COURSE SECTION MANAGEMENT
    // ==========================================

    [HttpGet("course-sections")]
public async Task<IActionResult> CourseSections()
{
    var sections = await db.CourseSections
        .AsNoTracking()
        .Select(s => new
        {
            s.SectionID,
            s.OfferingID,
            s.SectionCode,
            s.Capacity,
            s.Status,
            CourseID = s.Offering!.CourseID,
            s.Offering.SemesterID,
            s.Offering.ProgramID
        })
        .ToListAsync();

    return Ok(sections);
}

   [HttpGet("course-sections/{id:int}")]
public async Task<IActionResult> GetCourseSection(int id)
{
    var section = await db.CourseSections
        .AsNoTracking()
        .Where(s => s.SectionID == id)
        .Select(s => new
        {
            s.SectionID,
            s.OfferingID,
            s.SectionCode,
            s.Capacity,
            s.Status,
            CourseID = s.Offering!.CourseID,
            s.Offering.SemesterID,
            s.Offering.ProgramID
        })
        .FirstOrDefaultAsync();

    if (section == null)
        return NotFound("Course section not found.");

    return Ok(section);
}

    // POST: api/admin/reference/course-sections
    [HttpPost("course-sections")]
    public async Task<IActionResult> CreateCourseSection(CourseSection x)
    {
        // Validate offering
        var offeringExists = await db.CourseOfferings
            .AnyAsync(o => o.OfferingID == x.OfferingID);

        if (!offeringExists)
            return BadRequest("The specified course offering does not exist.");

        // Validate section code
        x.SectionCode = x.SectionCode?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(x.SectionCode))
            return BadRequest("SectionCode is required.");

        if (x.SectionCode.Length > 20)
            return BadRequest("SectionCode cannot exceed 20 characters.");

        // Validate capacity
        if (x.Capacity <= 0)
            return BadRequest("Capacity must be greater than zero.");

        // Validate status
        x.Status = x.Status?.Trim() ?? string.Empty;

        var allowedStatuses = new[]
{
    "Open",
    "Full",
    "Closed",
    "Completed",
    "Cancelled"
};

if (!allowedStatuses.Contains(x.Status))
    return BadRequest(
        "Status must be Open, Full, Closed, Completed, or Cancelled.");

        // Prevent duplicate section codes within the same offering
        var duplicate = await db.CourseSections.AnyAsync(s =>
            s.OfferingID == x.OfferingID &&
            s.SectionCode == x.SectionCode);

        if (duplicate)
            return Conflict(
                "This section code already exists for the selected offering.");

        // Set system-controlled values
        x.SectionID = 0;

        // Do not accept a client-supplied navigation object
        x.Offering = null!;

        db.CourseSections.Add(x);

        await db.SaveChangesAsync();

        return Created(
            $"api/admin/reference/course-sections/{x.SectionID}",
            new
            {
                x.SectionID,
                x.OfferingID,
                x.SectionCode,
                x.Capacity,
                x.Status
            });
    }

    // PUT: api/admin/reference/course-sections/{id}
    [HttpPut("course-sections/{id:int}")]
    public async Task<IActionResult> UpdateCourseSection(
        int id,
        CourseSection x)
    {
        var section = await db.CourseSections
        
            .FirstOrDefaultAsync(s => s.SectionID == id);

        if (section == null)
            return NotFound("Course section not found.");

        // Validate offering
        if (!await db.CourseOfferings.AnyAsync(o =>
            o.OfferingID == x.OfferingID))
        {
            return BadRequest("The specified course offering does not exist.");
        }

        // Validate section code
        x.SectionCode = x.SectionCode?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(x.SectionCode))
            return BadRequest("SectionCode is required.");

        if (x.SectionCode.Length > 20)
            return BadRequest("SectionCode cannot exceed 20 characters.");

        // Validate capacity
        if (x.Capacity <= 0)
            return BadRequest("Capacity must be greater than zero.");

        // Validate status
        x.Status = x.Status?.Trim() ?? string.Empty;

        var allowedStatuses = new[]
        {
            "Planned",
            "Open",
            "Closed",
            "Cancelled"
        };

        if (!allowedStatuses.Contains(x.Status))
            return BadRequest(
                "Status must be Planned, Open, Closed, or Cancelled.");

        // Prevent duplicate section codes
        var duplicate = await db.CourseSections.AnyAsync(s =>
            s.SectionID != id &&
            s.OfferingID == x.OfferingID &&
            s.SectionCode == x.SectionCode);

        if (duplicate)
            return Conflict(
                "This section code already exists for the selected offering.");

        section.OfferingID = x.OfferingID;
        section.SectionCode = x.SectionCode;
        section.Capacity = x.Capacity;
        section.Status = x.Status;

        await db.SaveChangesAsync();

        return Ok(new
        {
            section.SectionID,
            section.OfferingID,
            section.SectionCode,
            section.Capacity,
            section.Status
        });
    }


// ==========================================
// INSTRUCTOR ASSIGNMENT
// ==========================================

// POST: api/admin/reference/instructor-assignments
[HttpPost("instructor-assignments")]
public async Task<IActionResult> CreateInstructorAssignment(
    [FromBody] CreateInstructorAssignmentRequest request)
{
    // 1. Validate section
    var section = await db.CourseSections
    .FirstOrDefaultAsync(x => x.SectionID == request.SectionID);

    if (section == null)
        return NotFound("Course section not found.");

    // 2. Validate instructor
    var instructor = await db.Instructors
        .FirstOrDefaultAsync(x =>
            x.InstructorID == request.InstructorID);

    if (instructor == null)
        return NotFound("Instructor not found.");

    if (!instructor.IsActive)
        return BadRequest("This instructor is inactive.");

    // 3. Ensure instructor and course belong to same department
    var offering = await db.CourseOfferings
    .FirstOrDefaultAsync(x => x.OfferingID == section.OfferingID);

if (offering == null)
    return BadRequest("Course offering not found.");

var course = await db.Courses
    .FirstOrDefaultAsync(x => x.CourseID == offering.CourseID);

if (course == null)
    return BadRequest("Course not found.");

if (instructor.DepartmentID != course.DepartmentID)
    return BadRequest(
        "The instructor and course must belong to the same department.");

    // 4. Prevent duplicate assignment
    var alreadyAssigned = await db.InstructorAssignments
        .AnyAsync(x =>
            x.SectionID == request.SectionID &&
            x.InstructorID == request.InstructorID);

    if (alreadyAssigned)
        return Conflict(
            "This instructor is already assigned to this section.");

    // 5. Create assignment
    var assignment = new InstructorAssignment
    {
        SectionID = request.SectionID,
        InstructorID = request.InstructorID,
        AssignedByUserID = UserId,
        AssignedAt = DateTime.UtcNow
    };

    db.InstructorAssignments.Add(assignment);

    await db.SaveChangesAsync();

    // 6. Record audit log
    await audit.WriteAsync(
        User,
        "ASSIGN_INSTRUCTOR",
        "InstructorAssignments",
        assignment.AssignmentID.ToString(),
        "Instructor assigned to course section.",
        HttpContext);

    return Created(
        $"api/admin/reference/instructor-assignments/{assignment.AssignmentID}",
        new
        {
            assignment.AssignmentID,
            assignment.SectionID,
            assignment.InstructorID,
            assignment.AssignedByUserID,
            assignment.AssignedAt
        });
}

}
