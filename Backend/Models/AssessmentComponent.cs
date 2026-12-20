// namespace CourseManagement.Api.Models;
// public class AssessmentComponent
// {
//     public int AssessmentID { get; set; }
//     public int SectionID { get; set; }
//     public string AssessmentName { get; set; } = string.Empty;
//     public decimal MaximumMark { get; set; }
//     public decimal WeightPercentage { get; set; }
//     public byte DisplayOrder { get; set; }
//     public DateTime CreatedAt { get; set; }
// }



namespace CourseManagement.Api.Models;

public class AssessmentComponent
{
    public int AssessmentID { get; set; }

    public int SectionID { get; set; }

    public string AssessmentName { get; set; } = string.Empty;

    // Midterm, Assignment, or FinalExam
    public string AssessmentType { get; set; } = string.Empty;

    public decimal MaximumMark { get; set; }

    public decimal WeightPercentage { get; set; }

    public byte DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }
}
