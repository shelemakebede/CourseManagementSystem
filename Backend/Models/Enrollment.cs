namespace CourseManagement.Api.Models;

public class Enrollment
{
    public int EnrollmentID { get; set; }
    public int SectionID { get; set; }
    public int StudentID { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public byte AttemptNumber { get; set; }
    public string EnrollmentStatus { get; set; } = string.Empty;
    public int CreatedByUserID { get; set; }

    // Navigation properties
    public Student Student { get; set; } = null!;
    public CourseSection Section { get; set; } = null!;
}