namespace CourseManagement.Api.Models;

public class CoursePrerequisite
{
    public int CoursePrerequisiteID { get; set; }

    public int CourseID { get; set; }

    public int PrerequisiteCourseID { get; set; }
}