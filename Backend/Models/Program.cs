namespace CourseManagement.Api.Models;
public class Program
{
    public int ProgramID { get; set; }
    public int DepartmentID { get; set; }
    public string ProgramCode { get; set; } = string.Empty;
    public string ProgramName { get; set; } = string.Empty;
    public byte DurationYears { get; set; }
    public string? Description { get; set; } = null;
    public bool IsActive { get; set; }
}
