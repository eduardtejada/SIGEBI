using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Loans;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Loans;

namespace SIGEBI.Persistence.Repositories.Loans;

public class LoanRepository : BaseRepository<Loan>, ILoanRepository
{
    public LoanRepository(SIGEBIContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Loan>> GetByUserIdAsync(Guid userId)
    {
        return await DbSet.AsNoTracking()
            .Where(l => l.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetByBookIdAsync(Guid bookId)
    {
        return await DbSet.AsNoTracking()
            .Where(l => l.BookId == bookId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetOverdueAsync()
    {
        var now = DateTime.UtcNow;
        return await DbSet.AsNoTracking()
            .Where(l => l.Status == LoanStatus.Active && l.DueDate < now)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetByStatusAsync(LoanStatus status)
    {
        return await DbSet.AsNoTracking()
            .Where(l => l.Status == status)
            .ToListAsync();
    }
}
