namespace CourseManagement.Api.Models;
public class Department
{
    public int DepartmentID { get; set; }
    public int? HeadUserID { get; set; }
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string? Description { get; set; } = null;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
