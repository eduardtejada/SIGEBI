namespace SIGEBI.Application.Dtos.Penalties;

public class PenaltyDto : DtoBase
{
    public Guid UserId { get; set; }
    public Guid LoanId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? ResolvedAt { get; set; }
    public string? ResolvedBy { get; set; }
    public string? ResolutionReason { get; set; }
}
