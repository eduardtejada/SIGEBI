using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Reports;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Reports;

namespace SIGEBI.Persistence.Repositories.Reports;

public class AuditLogRepository : BaseRepository<AuditLog>, IAuditLogRepository
{
    public AuditLogRepository(SIGEBIContext context) : base(context)
    {
    }

    public async Task<IEnumerable<AuditLog>> GetByModuleAsync(string module)
    {
        return await DbSet.AsNoTracking()
            .Where(a => a.Module == module)
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> GetByActorAsync(string actor)
    {
        return await DbSet.AsNoTracking()
            .Where(a => a.Actor == actor)
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        return await DbSet.AsNoTracking()
            .Where(a => a.Timestamp >= from && a.Timestamp <= to)
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }
}
