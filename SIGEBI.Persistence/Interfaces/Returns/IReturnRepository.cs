using SIGEBI.Domain.Entities.Returns;
using SIGEBI.Domain.Repository;

namespace SIGEBI.Persistence.Interfaces.Returns;

public interface IReturnRepository : IBaseRepository<Return>
{
    Task<Return?> GetByLoanIdAsync(Guid loanId);
    Task<IEnumerable<Return>> GetLateReturnsAsync();
    Task<IEnumerable<Return>> GetByProcessedByUserIdAsync(Guid userId);
}
