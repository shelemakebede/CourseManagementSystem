namespace CourseManagement.Api.Models;

public class FinalGrade
{
    public int FinalGradeID { get; set; }
    public int EnrollmentID { get; set; }
    public int? GradeScaleDetailID { get; set; }
    public decimal FinalMark { get; set; }
    public string GradeStatus { get; set; } = "Draft";
    public int? SubmittedByUserID { get; set; }
    public int? ApprovedByUserID { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation property
    public Enrollment Enrollment { get; set; } = null!;
}