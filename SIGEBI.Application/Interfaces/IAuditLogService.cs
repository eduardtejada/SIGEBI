using SIGEBI.Domain.Base;
using SIGEBI.Application.Dtos.Reports;

namespace SIGEBI.Application.Interfaces;

public interface IAuditLogService
{
    Task<OperationResult<IEnumerable<AuditLogDto>>> GetAllAsync();
    Task<OperationResult<AuditLogDto>> GetByIdAsync(Guid id);
    Task<OperationResult<IEnumerable<AuditLogDto>>> GetByModuleAsync(string module);
    Task<OperationResult<IEnumerable<AuditLogDto>>> GetByActorAsync(string actor);
    Task<OperationResult<IEnumerable<AuditLogDto>>> GetByDateRangeAsync(DateTime from, DateTime to);
    Task<OperationResult> SaveAsync(SaveAuditLogDto dto);
}
