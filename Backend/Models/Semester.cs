namespace CourseManagement.Api.Models;

public class Semester
{
    public int SemesterID { get; set; }

    public int AcademicYearID { get; set; }

    public string SemesterName { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public DateOnly RegistrationStartDate { get; set; }

    public DateOnly RegistrationEndDate { get; set; }

    public string Status { get; set; } = string.Empty;
}
