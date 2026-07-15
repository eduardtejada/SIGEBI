using SIGEBI.Domain.Base;
using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Returns;

namespace SIGEBI.Application.Interfaces;

public interface IReturnService : IBaseService<ReturnDto, SaveReturnDto, UpdateReturnDto>
{
    Task<OperationResult<IEnumerable<ReturnDto>>> GetLateReturnsAsync();
}
