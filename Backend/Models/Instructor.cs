namespace CourseManagement.Api.Models;
public class Instructor
{
    public int InstructorID { get; set; }
    public int UserID { get; set; }
    public int DepartmentID { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; } = null;
    public string LastName { get; set; } = string.Empty;
    public string? AcademicTitle { get; set; } = null;
    public string? PhoneNumber { get; set; } = null;
    public bool IsActive { get; set; }
}
