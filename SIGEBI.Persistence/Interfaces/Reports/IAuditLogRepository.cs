using SIGEBI.Domain.Entities.Reports;
using SIGEBI.Domain.Repository;

namespace SIGEBI.Persistence.Interfaces.Reports;

public interface IAuditLogRepository : IBaseRepository<AuditLog>
{
    Task<IEnumerable<AuditLog>> GetByModuleAsync(string module);
    Task<IEnumerable<AuditLog>> GetByActorAsync(string actor);
    Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime from, DateTime to);
}
