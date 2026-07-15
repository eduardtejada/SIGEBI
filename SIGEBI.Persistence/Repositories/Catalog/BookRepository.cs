using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Catalog;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Catalog;

namespace SIGEBI.Persistence.Repositories.Catalog;

public class BookRepository : BaseRepository<Book>, IBookRepository
{
    public BookRepository(SIGEBIContext context) : base(context)
    {
    }

    public async Task<Book?> GetByIsbnAsync(string isbn)
    {
        return await DbSet.AsNoTracking()
            .FirstOrDefaultAsync(b => b.ISBN == isbn);
    }

    public async Task<IEnumerable<Book>> GetByStatusAsync(BookStatus status)
    {
        return await DbSet.AsNoTracking()
            .Where(b => b.Status == status)
            .ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetAvailableAsync()
    {
        return await DbSet.AsNoTracking()
            .Where(b => b.Status == BookStatus.Available)
            .ToListAsync();
    }
}
