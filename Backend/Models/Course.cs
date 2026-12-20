namespace CourseManagement.Api.Models;
public class Course
{
    public int CourseID { get; set; }
    public int DepartmentID { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string? Description { get; set; } = null;
    public decimal CreditHours { get; set; }
    public byte? CourseLevel { get; set; }
    public string CourseCategory { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
