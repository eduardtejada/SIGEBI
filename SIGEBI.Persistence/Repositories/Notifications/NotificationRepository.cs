using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Entities.Notifications;
using SIGEBI.Persistence.Base;
using SIGEBI.Persistence.Context;
using SIGEBI.Persistence.Interfaces.Notifications;

namespace SIGEBI.Persistence.Repositories.Notifications;

public class NotificationRepository : BaseRepository<Notification>, INotificationRepository
{
    public NotificationRepository(SIGEBIContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId)
    {
        return await DbSet.AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.SentAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(Guid userId)
    {
        return await DbSet.AsNoTracking()
            .Where(n => n.UserId == userId && !n.WasRead)
            .OrderByDescending(n => n.SentAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetByTypeAsync(NotificationType type)
    {
        return await DbSet.AsNoTracking()
            .Where(n => n.Type == type)
            .ToListAsync();
    }
}
