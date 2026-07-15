namespace SIGEBI.Application.Dtos.Loans;


public class SaveLoanDto
{
    public Guid UserId { get; set; }
    public Guid BookId { get; set; }
    public DateTime DueDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}
