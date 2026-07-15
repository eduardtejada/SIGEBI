using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Returns;

public class Return : AuditEntity
{
    public Guid Id { get; set; }
    public Guid LoanId { get; set; }
    public Guid ProcessedByUserId { get; set; }
    public DateTime ReturnDate { get; set; }
    public bool IsLate { get; set; }
    public string? Observations { get; set; }
}
