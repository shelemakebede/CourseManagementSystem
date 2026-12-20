namespace CourseManagement.Api.Models;
public class AcademicYear
{
    public int AcademicYearID { get; set; }
    public string YearName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
