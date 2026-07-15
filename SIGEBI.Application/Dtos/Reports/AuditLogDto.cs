namespace SIGEBI.Application.Dtos.Reports;

public class AuditLogDto
{
    public Guid Id { get; set; }
    public string Actor { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public bool WasSuccessful { get; set; }
}
