using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Penalties;

public enum PenaltyStatus { Active, Resolved }

public class Penalty : AuditEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid LoanId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public PenaltyStatus Status { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolvedBy { get; set; }
    public string? ResolutionReason { get; set; }
}
