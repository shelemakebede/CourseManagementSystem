namespace CourseManagement.Api.Models;
public class GradeScale
{
    public int GradeScaleID { get; set; }
    public int? AcademicYearID { get; set; }
    public string ScaleName { get; set; } = string.Empty;
    public string? Description { get; set; } = null;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
