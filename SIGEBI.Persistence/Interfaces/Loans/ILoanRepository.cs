using SIGEBI.Domain.Entities.Loans;
using SIGEBI.Domain.Repository;

namespace SIGEBI.Persistence.Interfaces.Loans;

public interface ILoanRepository : IBaseRepository<Loan>
{
    Task<IEnumerable<Loan>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Loan>> GetByBookIdAsync(Guid bookId);
    Task<IEnumerable<Loan>> GetOverdueAsync();
    Task<IEnumerable<Loan>> GetByStatusAsync(LoanStatus status);
}
