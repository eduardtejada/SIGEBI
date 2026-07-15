using SIGEBI.Domain.Base;
using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Penalties;

namespace SIGEBI.Application.Interfaces;

public interface IPenaltyService : IBaseService<PenaltyDto, SavePenaltyDto, UpdatePenaltyDto>
{
    Task<OperationResult<IEnumerable<PenaltyDto>>> GetByUserIdAsync(Guid userId);

    Task<OperationResult<IEnumerable<PenaltyDto>>> GetActiveAsync();

    Task<OperationResult> ResolveAsync(UpdatePenaltyDto dto);
}
