namespace SIGEBI.Application.Dtos.Loans;


public class UpdateLoanDto
{
    public Guid Id { get; set; }
    public DateTime DueDate { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
}
