
namespace CourseManagement.Api.Models;

public class Curriculum
{
    public int CurriculumID { get; set; }

    public int ProgramID { get; set; }

    public int EffectiveFromAcademicYearID { get; set; }

    public int? EffectiveToAcademicYearID { get; set; }

    public string VersionCode { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
