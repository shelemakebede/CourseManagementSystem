
using System.ComponentModel.DataAnnotations;

namespace CourseManagement.Api.DTOs;

// Common account information
public abstract class CreateAccountRequest
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(256, MinimumLength = 10)]
    public string Password { get; set; } = string.Empty;
}

// Create an Administrator
public sealed class CreateAdministratorRequest : CreateAccountRequest
{
}

// Create a Student and the associated User account
public sealed class CreateStudentRequest : CreateAccountRequest
{
    [Required]
    [StringLength(30)]
    public string StudentNumber { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int ProgramID { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int AdmissionAcademicYearID { get; set; }

    [Required]
    [StringLength(60)]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(60)]
    public string? MiddleName { get; set; }

    [Required]
    [StringLength(60)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Gender { get; set; }

    [StringLength(20)]
    public string? PhoneNumber { get; set; }
}

// Create an Instructor and the associated User account
public sealed class CreateInstructorRequest : CreateAccountRequest
{
    [Required]
    [StringLength(30)]
    public string EmployeeNumber { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int DepartmentID { get; set; }

    [Required]
    [StringLength(60)]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(60)]
    public string? MiddleName { get; set; }

    [Required]
    [StringLength(60)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(80)]
    public string? AcademicTitle { get; set; }

    [StringLength(20)]
    public string? PhoneNumber { get; set; }
}

// Create a Department Head and assign the account to a department
public sealed class CreateDepartmentHeadRequest : CreateAccountRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int DepartmentID { get; set; }
}

// Account activation/deactivation
public sealed class UpdateUserStatusRequest
{
    public bool IsActive { get; set; }
}
