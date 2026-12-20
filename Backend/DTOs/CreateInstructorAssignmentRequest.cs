namespace CourseManagement.Api.DTOs;

public class CreateInstructorAssignmentRequest
{
    public int SectionID { get; set; }

    public int InstructorID { get; set; }
}