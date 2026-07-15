using SIGEBI.Domain.Entities.Notifications;
using SIGEBI.Domain.Repository;

namespace SIGEBI.Persistence.Interfaces.Notifications;

public interface INotificationRepository : IBaseRepository<Notification>
{
    Task<IEnumerable<Notification>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(Guid userId);
    Task<IEnumerable<Notification>> GetByTypeAsync(NotificationType type);
}
