namespace SIGEBI.Application.Dtos.Reports;


public class SaveAuditLogDto
{
    public string Actor { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool WasSuccessful { get; set; }
}
