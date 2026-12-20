namespace CourseManagement.Api.Models;

public class CurriculumCourse
{
    public int CurriculumCourseID { get; set; }

    public int CurriculumID { get; set; }

    public int CourseID { get; set; }

    public byte StudyYear { get; set; }

    public byte RecommendedSemester { get; set; }

    public string CourseType { get; set; } = string.Empty;
}