namespace CourseManagement.Api.Models;
public class InstructorAssignment
{
    public int AssignmentID { get; set; }
    public int SectionID { get; set; }
    public int InstructorID { get; set; }
    public int AssignedByUserID { get; set; }
    public DateTime AssignedAt { get; set; }
}
