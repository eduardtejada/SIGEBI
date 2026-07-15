using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Users;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Users;

namespace SIGEBI.Persistence.Repositories.Users;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(SIGEBIContext context) : base(context)
    {
    }

    public async Task<User?> GetByInstitutionalIdAsync(string institutionalId)
    {
        return await DbSet.AsNoTracking()
            .FirstOrDefaultAsync(u => u.InstitutionalId == institutionalId);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await DbSet.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<User>> GetByTypeAsync(UserType type)
    {
        return await DbSet.AsNoTracking()
            .Where(u => u.Type == type)
            .ToListAsync();
    }
}
