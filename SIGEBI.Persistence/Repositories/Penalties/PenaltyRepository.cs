using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Penalties;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Penalties;

namespace SIGEBI.Persistence.Repositories.Penalties;

public class PenaltyRepository : BaseRepository<Penalty>, IPenaltyRepository
{
    public PenaltyRepository(SIGEBIContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Penalty>> GetByUserIdAsync(Guid userId)
    {
        return await DbSet.AsNoTracking()
            .Where(p => p.UserId == userId)
            .ToListAsync();
    }

    public async Task<Penalty?> GetByLoanIdAsync(Guid loanId)
    {
        return await DbSet.AsNoTracking()
            .FirstOrDefaultAsync(p => p.LoanId == loanId);
    }

    public async Task<IEnumerable<Penalty>> GetActiveAsync()
    {
        return await DbSet.AsNoTracking()
            .Where(p => p.Status == PenaltyStatus.Active)
            .ToListAsync();
    }
}
