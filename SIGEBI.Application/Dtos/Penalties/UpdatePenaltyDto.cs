namespace SIGEBI.Application.Dtos.Penalties;


public class UpdatePenaltyDto
{
    public Guid Id { get; set; }
    public string ResolutionReason { get; set; } = string.Empty;
    public string UpdatedBy { get; set; } = string.Empty;
}
