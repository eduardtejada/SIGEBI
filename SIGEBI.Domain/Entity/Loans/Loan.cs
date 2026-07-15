using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Loans;

public enum LoanStatus { Pending, Active, Returned, Overdue }

public class Loan : AuditEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid BookId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public LoanStatus Status { get; set; }

    /// <summary>
    /// RN-PRE: detecta automáticamente si el préstamo superó su fecha límite.
    /// </summary>
    public bool IsOverdue() => DateTime.UtcNow > DueDate && Status == LoanStatus.Active;
}
