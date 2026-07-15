namespace SIGEBI.Application.Dtos.Returns;


public class SaveReturnDto
{
    public Guid LoanId { get; set; }
    public Guid ProcessedByUserId { get; set; }
    public string? Observations { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}
