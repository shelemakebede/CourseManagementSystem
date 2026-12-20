namespace CourseManagement.Api.Models;
public class StudentAssessmentMark
{
    public int MarkID { get; set; }
    public int AssessmentID { get; set; }
    public int EnrollmentID { get; set; }
    public decimal MarkObtained { get; set; }
    public int RecordedByInstructorID { get; set; }
    public DateTime RecordedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
