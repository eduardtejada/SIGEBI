using SIGEBI.Application.Dtos.Penalties;
using SIGEBI.Application.Interfaces;
using SIGEBI.Domain.Base;
using SIGEBI.Domain.Entities.Penalties;
using SIGEBI.Persistence.Interfaces.Penalties;
using SIGEBI.Persistence.Interfaces.Users;

namespace SIGEBI.Application.Services;

/// <summary>
/// Implementa la lógica de negocio del módulo Penalties.
/// Encapsula la regla de negocio RN-PEN: un usuario con una penalización activa
/// no puede solicitar nuevos préstamos hasta que ésta sea resuelta.
/// </summary>
public class PenaltyService : IPenaltyService
{
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly IUserRepository _userRepository;

    public PenaltyService(IPenaltyRepository penaltyRepository, IUserRepository userRepository)
    {
        _penaltyRepository = penaltyRepository;
        _userRepository = userRepository;
    }

    public async Task<OperationResult<IEnumerable<PenaltyDto>>> GetAllAsync()
    {
        var penalties = await _penaltyRepository.GetAllAsync();
        return OperationResult<IEnumerable<PenaltyDto>>.Success(penalties.Select(ToDto));
    }

    public async Task<OperationResult<PenaltyDto>> GetByIdAsync(Guid id)
    {
        var penalty = await _penaltyRepository.GetByIdAsync(id);
        if (penalty is null)
        {
            return OperationResult<PenaltyDto>.Failure("La penalización solicitada no existe.");
        }

        return OperationResult<PenaltyDto>.Success(ToDto(penalty));
    }

    public async Task<OperationResult<IEnumerable<PenaltyDto>>> GetByUserIdAsync(Guid userId)
    {
        var penalties = await _penaltyRepository.GetByUserIdAsync(userId);
        return OperationResult<IEnumerable<PenaltyDto>>.Success(penalties.Select(ToDto));
    }

    public async Task<OperationResult<IEnumerable<PenaltyDto>>> GetActiveAsync()
    {
        var penalties = await _penaltyRepository.GetActiveAsync();
        return OperationResult<IEnumerable<PenaltyDto>>.Success(penalties.Select(ToDto));
    }

    public async Task<OperationResult> SaveAsync(SavePenaltyDto dto)
    {
        var user = await _userRepository.GetByIdAsync(dto.UserId);
        if (user is null)
        {
            return OperationResult.Failure("El usuario solicitado no existe.");
        }

        var penalty = new Penalty
        {
            Id = Guid.NewGuid(),
            UserId = dto.UserId,
            LoanId = dto.LoanId,
            Reason = dto.Reason,
            Status = PenaltyStatus.Active,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        await _penaltyRepository.AddAsync(penalty);

        // RN-PEN: mientras tenga una penalización activa, el usuario queda bloqueado para préstamos.
        user.HasActivePenalty = true;
        await _userRepository.UpdateAsync(user);

        return OperationResult.Success("Penalización registrada exitosamente.");
    }

    public Task<OperationResult> UpdateAsync(UpdatePenaltyDto dto) => ResolveAsync(dto);

    public async Task<OperationResult> ResolveAsync(UpdatePenaltyDto dto)
    {
        var penalty = await _penaltyRepository.GetByIdAsync(dto.Id);
        if (penalty is null)
        {
            return OperationResult.Failure("La penalización solicitada no existe.");
        }

        if (penalty.Status == PenaltyStatus.Resolved)
        {
            return OperationResult.Failure("Esta penalización ya fue resuelta previamente.");
        }

        penalty.Status = PenaltyStatus.Resolved;
        penalty.ResolvedAt = DateTime.UtcNow;
        penalty.ResolvedBy = dto.UpdatedBy;
        penalty.ResolutionReason = dto.ResolutionReason;
        penalty.UpdatedAt = DateTime.UtcNow;
        penalty.UpdatedBy = dto.UpdatedBy;

        await _penaltyRepository.UpdateAsync(penalty);

        // RN-PEN: si el usuario no tiene otras penalizaciones activas, se le desbloquea.
        var remainingActive = await _penaltyRepository.GetActiveAsync();
        var hasOtherActive = remainingActive.Any(p => p.UserId == penalty.UserId && p.Id != penalty.Id);
        if (!hasOtherActive)
        {
            var user = await _userRepository.GetByIdAsync(penalty.UserId);
            if (user is not null)
            {
                user.HasActivePenalty = false;
                await _userRepository.UpdateAsync(user);
            }
        }

        return OperationResult.Success("Penalización resuelta exitosamente.");
    }

    public async Task<OperationResult> RemoveAsync(Guid id)
    {
        var penalty = await _penaltyRepository.GetByIdAsync(id);
        if (penalty is null)
        {
            return OperationResult.Failure("La penalización solicitada no existe.");
        }

        await _penaltyRepository.DeleteAsync(id);
        return OperationResult.Success("Penalización eliminada exitosamente.");
    }

    private static PenaltyDto ToDto(Penalty penalty) => new()
    {
        Id = penalty.Id,
        UserId = penalty.UserId,
        LoanId = penalty.LoanId,
        Reason = penalty.Reason,
        Status = penalty.Status.ToString(),
        ResolvedAt = penalty.ResolvedAt,
        ResolvedBy = penalty.ResolvedBy,
        ResolutionReason = penalty.ResolutionReason,
        CreatedAt = penalty.CreatedAt,
        CreatedBy = penalty.CreatedBy,
        UpdatedAt = penalty.UpdatedAt,
        UpdatedBy = penalty.UpdatedBy
    };
}
