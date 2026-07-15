using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Returns;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Returns;

namespace SIGEBI.Persistence.Repositories.Returns;

public class ReturnRepository : BaseRepository<Return>, IReturnRepository
{
    public ReturnRepository(SIGEBIContext context) : base(context)
    {
    }

    public async Task<Return?> GetByLoanIdAsync(Guid loanId)
    {
        return await DbSet.AsNoTracking()
            .FirstOrDefaultAsync(r => r.LoanId == loanId);
    }

    public async Task<IEnumerable<Return>> GetLateReturnsAsync()
    {
        return await DbSet.AsNoTracking()
            .Where(r => r.IsLate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Return>> GetByProcessedByUserIdAsync(Guid userId)
    {
        return await DbSet.AsNoTracking()
            .Where(r => r.ProcessedByUserId == userId)
            .ToListAsync();
    }
}
