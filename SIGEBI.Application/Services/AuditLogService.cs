using SIGEBI.Application.Dtos.Reports;
using SIGEBI.Application.Interfaces;
using SIGEBI.Domain.Base;
using SIGEBI.Domain.Entities.Reports;
using SIGEBI.Persistence.Interfaces.Reports;

namespace SIGEBI.Application.Services;

/// <summary>
/// Implementa la lógica de negocio del módulo Reports (auditoría del sistema).
/// </summary>
public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditLogService(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public async Task<OperationResult<IEnumerable<AuditLogDto>>> GetAllAsync()
    {
        var logs = await _auditLogRepository.GetAllAsync();
        return OperationResult<IEnumerable<AuditLogDto>>.Success(logs.Select(ToDto));
    }

    public async Task<OperationResult<AuditLogDto>> GetByIdAsync(Guid id)
    {
        var log = await _auditLogRepository.GetByIdAsync(id);
        if (log is null)
        {
            return OperationResult<AuditLogDto>.Failure("El registro de auditoría solicitado no existe.");
        }

        return OperationResult<AuditLogDto>.Success(ToDto(log));
    }

    public async Task<OperationResult<IEnumerable<AuditLogDto>>> GetByModuleAsync(string module)
    {
        var logs = await _auditLogRepository.GetByModuleAsync(module);
        return OperationResult<IEnumerable<AuditLogDto>>.Success(logs.Select(ToDto));
    }

    public async Task<OperationResult<IEnumerable<AuditLogDto>>> GetByActorAsync(string actor)
    {
        var logs = await _auditLogRepository.GetByActorAsync(actor);
        return OperationResult<IEnumerable<AuditLogDto>>.Success(logs.Select(ToDto));
    }

    public async Task<OperationResult<IEnumerable<AuditLogDto>>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        if (from > to)
        {
            return OperationResult<IEnumerable<AuditLogDto>>.Failure("La fecha inicial no puede ser mayor a la fecha final.");
        }

        var logs = await _auditLogRepository.GetByDateRangeAsync(from, to);
        return OperationResult<IEnumerable<AuditLogDto>>.Success(logs.Select(ToDto));
    }

    public async Task<OperationResult> SaveAsync(SaveAuditLogDto dto)
    {
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),
            Actor = dto.Actor,
            ActionType = dto.ActionType,
            Module = dto.Module,
            Description = dto.Description,
            Timestamp = DateTime.UtcNow,
            WasSuccessful = dto.WasSuccessful
        };

        // RN-AUD: el registro se persiste una sola vez y nunca se modifica ni se elimina.
        await _auditLogRepository.AddAsync(log);
        return OperationResult.Success("Evento de auditoría registrado exitosamente.");
    }

    private static AuditLogDto ToDto(AuditLog log) => new()
    {
        Id = log.Id,
        Actor = log.Actor,
        ActionType = log.ActionType,
        Module = log.Module,
        Description = log.Description,
        Timestamp = log.Timestamp,
        WasSuccessful = log.WasSuccessful
    };
}
