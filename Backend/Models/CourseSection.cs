
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseManagement.Api.Models;

public class CourseSection
{
    public int SectionID { get; set; }

    public int OfferingID { get; set; }

    public string SectionCode { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public string Status { get; set; } = string.Empty;

    [ForeignKey(nameof(OfferingID))]
    public CourseOffering? Offering { get; set; }
}
