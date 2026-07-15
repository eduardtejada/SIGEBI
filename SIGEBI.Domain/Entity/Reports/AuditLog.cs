namespace SIGEBI.Domain.Entities.Reports;

/// <summary>
/// RN-AUD: registro inmutable de toda acción relevante del sistema.
/// </summary>
public class AuditLog
{
    public Guid Id { get; set; }
    public string Actor { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public bool WasSuccessful { get; set; }
}
