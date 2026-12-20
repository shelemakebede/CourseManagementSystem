namespace CourseManagement.Api.Models;
public class GradeScaleDetail
{
    public int GradeScaleDetailID { get; set; }
    public int GradeScaleID { get; set; }
    public string LetterGrade { get; set; } = string.Empty;
    public decimal MinimumMark { get; set; }
    public decimal MaximumMark { get; set; }
    public decimal GradePoint { get; set; }
    public bool IsPassing { get; set; }
}
