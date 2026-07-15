using SIGEBI.Domain.Entities.Penalties;
using SIGEBI.Domain.Repository;

namespace SIGEBI.Persistence.Interfaces.Penalties;

public interface IPenaltyRepository : IBaseRepository<Penalty>
{
    Task<IEnumerable<Penalty>> GetByUserIdAsync(Guid userId);
    Task<Penalty?> GetByLoanIdAsync(Guid loanId);
    Task<IEnumerable<Penalty>> GetActiveAsync();
}
