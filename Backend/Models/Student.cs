namespace CourseManagement.Api.Models;
public class Student
{
    public int StudentID { get; set; }
    public int UserID { get; set; }
    public int ProgramID { get; set; }
    public int AdmissionAcademicYearID { get; set; }
    public string StudentNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; } = null;
    public string LastName { get; set; } = string.Empty;
    public string? Gender { get; set; } = null;
    public string? PhoneNumber { get; set; } = null;
    public string EnrollmentStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
