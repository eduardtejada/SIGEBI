namespace SIGEBI.Application.Dtos.Penalties;


public class SavePenaltyDto
{
    public Guid UserId { get; set; }
    public Guid LoanId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}
