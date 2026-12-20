namespace CourseManagement.Api.Models;
public class CourseOffering
{
    public int OfferingID { get; set; }
    public int CourseID { get; set; }
    public int SemesterID { get; set; }
    public int ProgramID { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
