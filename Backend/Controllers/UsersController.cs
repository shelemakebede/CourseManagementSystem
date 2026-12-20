
using CourseManagement.Api.Data;
using CourseManagement.Api.DTOs;
using CourseManagement.Api.Models;
using CourseManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseManagement.Api.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = SystemRoles.Administrator)]
public sealed class UsersController(
    ApplicationDbContext db,
    IPasswordService passwords,
    IAuditService audit) : ControllerBase
{
    // GET: api/admin/users
    [HttpGet]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search,
        [FromQuery] string? role,
        [FromQuery] bool? isActive)
    {
        var query = db.Users
            .AsNoTracking()
            .Include(x => x.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();

            query = query.Where(x =>
                x.Username.Contains(term) ||
                x.Email.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(x => x.Role.RoleName == role.Trim());
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        var users = await query
            .OrderBy(x => x.Username)
            .Select(x => new
            {
                x.UserID,
                x.Username,
                x.Email,
                Role = x.Role.RoleName,
                x.IsActive,
                x.CreatedAt,
                x.UpdatedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    // GET: api/admin/users/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await db.Users
            .AsNoTracking()
            .Where(x => x.UserID == id)
            .Select(x => new
            {
                x.UserID,
                x.Username,
                x.Email,
                Role = x.Role.RoleName,
                x.IsActive,
                x.CreatedAt,
                x.UpdatedAt
            })
            .SingleOrDefaultAsync();

        return user == null
            ? NotFound(new { message = "User account not found." })
            : Ok(user);
    }

    // POST: api/admin/users/administrators
    [HttpPost("administrators")]
    public async Task<IActionResult> CreateAdministrator(
        CreateAdministratorRequest request)
    {
        var duplicate = await CheckDuplicateAccount(
            request.Username, request.Email);

        if (duplicate != null)
            return duplicate;

        var user = new User
        {
            RoleID = await GetRoleId(SystemRoles.Administrator),
            Username = request.Username.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwords.Hash(request.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);

        await db.SaveChangesAsync();

        await audit.WriteAsync(
            User, "CREATE", "Users", user.UserID.ToString(),
            "Administrator account created.", HttpContext);

        return CreatedAtAction(
            nameof(GetUser),
            new { id = user.UserID },
            new { user.UserID, user.Username, user.Email,
                  Role = SystemRoles.Administrator, user.IsActive });
    }

    // POST: api/admin/users/students
    [HttpPost("students")]
    public async Task<IActionResult> CreateStudent(
        CreateStudentRequest request)
    {
        var duplicate = await CheckDuplicateAccount(
            request.Username, request.Email);

        if (duplicate != null)
            return duplicate;

        if (await db.Students.AnyAsync(
            x => x.StudentNumber == request.StudentNumber.Trim()))
        {
            return Conflict(new { message = "Student number already exists." });
        }

        var program = await db.Programs
            .SingleOrDefaultAsync(x =>
                x.ProgramID == request.ProgramID && x.IsActive);

        if (program == null)
            return BadRequest(new { message = "Invalid or inactive program." });

        var academicYear = await db.AcademicYears
            .SingleOrDefaultAsync(x =>
                x.AcademicYearID == request.AdmissionAcademicYearID);

        if (academicYear == null)
            return BadRequest(new { message = "Admission academic year not found." });

        var user = new User
        {
            RoleID = await GetRoleId(SystemRoles.Student),
            Username = request.Username.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwords.Hash(request.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        try
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();

            var student = new Student
            {
                UserID = user.UserID,
                ProgramID = request.ProgramID,
                AdmissionAcademicYearID = request.AdmissionAcademicYearID,
                StudentNumber = request.StudentNumber.Trim(),
                FirstName = request.FirstName.Trim(),
                MiddleName = Clean(request.MiddleName),
                LastName = request.LastName.Trim(),
                Gender = Clean(request.Gender),
                PhoneNumber = Clean(request.PhoneNumber),
                EnrollmentStatus = "Active",
                CreatedAt = DateTime.UtcNow
            };

            db.Students.Add(student);
            await db.SaveChangesAsync();

            await transaction.CommitAsync();

            await audit.WriteAsync(
                User, "CREATE", "Students", student.StudentID.ToString(),
                "Student account and academic profile created.", HttpContext);

            return Ok(new
            {
                user.UserID,
                student.StudentID,
                user.Username,
                user.Email,
                student.StudentNumber,
                Role = SystemRoles.Student
            });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // POST: api/admin/users/instructors
    [HttpPost("instructors")]
    public async Task<IActionResult> CreateInstructor(
        CreateInstructorRequest request)
    {
        var duplicate = await CheckDuplicateAccount(
            request.Username, request.Email);

        if (duplicate != null)
            return duplicate;

        if (await db.Instructors.AnyAsync(
            x => x.EmployeeNumber == request.EmployeeNumber.Trim()))
        {
            return Conflict(new { message = "Employee number already exists." });
        }

        var department = await db.Departments
            .SingleOrDefaultAsync(x =>
                x.DepartmentID == request.DepartmentID && x.IsActive);

        if (department == null)
            return BadRequest(new { message = "Invalid or inactive department." });

        var user = new User
        {
            RoleID = await GetRoleId(SystemRoles.Instructor),
            Username = request.Username.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwords.Hash(request.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        try
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();

            var instructor = new Instructor
            {
                UserID = user.UserID,
                DepartmentID = request.DepartmentID,
                EmployeeNumber = request.EmployeeNumber.Trim(),
                FirstName = request.FirstName.Trim(),
                MiddleName = Clean(request.MiddleName),
                LastName = request.LastName.Trim(),
                AcademicTitle = Clean(request.AcademicTitle),
                PhoneNumber = Clean(request.PhoneNumber),
                IsActive = true
            };

            db.Instructors.Add(instructor);
            await db.SaveChangesAsync();

            await transaction.CommitAsync();

            await audit.WriteAsync(
                User, "CREATE", "Instructors",
                instructor.InstructorID.ToString(),
                "Instructor account and profile created.", HttpContext);

            return Ok(new
            {
                user.UserID,
                instructor.InstructorID,
                user.Username,
                user.Email,
                instructor.EmployeeNumber,
                Role = SystemRoles.Instructor
            });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // POST: api/admin/users/department-heads
    [HttpPost("department-heads")]
    public async Task<IActionResult> CreateDepartmentHead(
        CreateDepartmentHeadRequest request)
    {
        var duplicate = await CheckDuplicateAccount(
            request.Username, request.Email);

        if (duplicate != null)
            return duplicate;

        var department = await db.Departments
            .SingleOrDefaultAsync(x =>
                x.DepartmentID == request.DepartmentID && x.IsActive);

        if (department == null)
            return BadRequest(new { message = "Invalid or inactive department." });

        if (department.HeadUserID != null)
            return Conflict(new
            {
                message = "This department already has an assigned Department Head."
            });

        var user = new User
        {
            RoleID = await GetRoleId(SystemRoles.DepartmentHead),
            Username = request.Username.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwords.Hash(request.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        try
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();

            department.HeadUserID = user.UserID;
            await db.SaveChangesAsync();

            await transaction.CommitAsync();

            await audit.WriteAsync(
                User, "ASSIGN_DEPARTMENT_HEAD", "Departments",
                department.DepartmentID.ToString(),
                "Department Head account created and assigned.", HttpContext);

            return Ok(new
            {
                user.UserID,
                user.Username,
                user.Email,
                department.DepartmentID,
                department.DepartmentName,
                Role = SystemRoles.DepartmentHead
            });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // PATCH: api/admin/users/{id}/status
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id, UpdateUserStatusRequest request)
    {
        var user = await db.Users
            .SingleOrDefaultAsync(x => x.UserID == id);

        if (user == null)
            return NotFound(new { message = "User account not found." });

        if (user.UserID.ToString() ==
            User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            && !request.IsActive)
        {
            return BadRequest(new
            {
                message = "You cannot deactivate your own account."
            });
        }

        if (user.IsActive == request.IsActive)
            return Ok(new { message = "Account status is unchanged." });

        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        await audit.WriteAsync(
            User,
            request.IsActive ? "ACTIVATE" : "DEACTIVATE",
            "Users",
            user.UserID.ToString(),
            "Account status changed.", HttpContext);

        return Ok(new
        {
            user.UserID,
            user.Username,
            user.IsActive
        });
    }

    private async Task<int> GetRoleId(string roleName)
    {
        return await db.Roles
            .Where(x => x.RoleName == roleName)
            .Select(x => x.RoleID)
            .SingleAsync();
    }

    private async Task<IActionResult?> CheckDuplicateAccount(
        string username, string email)
    {
        var normalizedUsername = username.Trim();
        var normalizedEmail = email.Trim().ToLowerInvariant();

        var duplicate = await db.Users.AnyAsync(x =>
            x.Username == normalizedUsername ||
            x.Email == normalizedEmail);

        return duplicate
            ? Conflict(new
            {
                message = "Username or email address already exists."
            })
            : null;
    }

    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
