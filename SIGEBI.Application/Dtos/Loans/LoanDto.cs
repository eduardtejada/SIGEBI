namespace SIGEBI.Application.Dtos.Loans;

public class LoanDto : DtoBase
{
    public Guid UserId { get; set; }
    public Guid BookId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
