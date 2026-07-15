using SIGEBI.Domain.Base;
using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Users;

namespace SIGEBI.Application.Interfaces;

public interface IUserService : IBaseService<UserDto, SaveUserDto, UpdateUserDto>
{
    Task<OperationResult<UserDto>> GetByInstitutionalIdAsync(string institutionalId);

    Task<OperationResult<bool>> IsEligibleForLoanAsync(Guid userId);
}
