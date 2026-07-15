using SIGEBI.Domain.Base;

namespace SIGEBI.Application.Base;


public interface IBaseService<TDto, TSaveDto, TUpdateDto>
    where TDto : class
    where TSaveDto : class
    where TUpdateDto : class
{
    Task<OperationResult<IEnumerable<TDto>>> GetAllAsync();
    Task<OperationResult<TDto>> GetByIdAsync(Guid id);
    Task<OperationResult> SaveAsync(TSaveDto dto);
    Task<OperationResult> UpdateAsync(TUpdateDto dto);
    Task<OperationResult> RemoveAsync(Guid id);
}
