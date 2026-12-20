namespace CourseManagement.Api.Models;
public class AuditLog
{
    public long AuditLogID { get; set; }
    public int? UserID { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? RecordID { get; set; } = null;
    public string? Description { get; set; } = null;
    public string? IPAddress { get; set; } = null;
    public DateTime ActionDate { get; set; }
}
