using SIGEBI.Domain.Entities.Users;
using SIGEBI.Domain.Repository;

namespace SIGEBI.Persistence.Interfaces.Users;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByInstitutionalIdAsync(string institutionalId);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetByTypeAsync(UserType type);
}
