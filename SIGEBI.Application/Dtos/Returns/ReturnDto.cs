namespace SIGEBI.Application.Dtos.Returns;

public class ReturnDto : DtoBase
{
    public Guid LoanId { get; set; }
    public Guid ProcessedByUserId { get; set; }
    public DateTime ReturnDate { get; set; }
    public bool IsLate { get; set; }
    public string? Observations { get; set; }
}
