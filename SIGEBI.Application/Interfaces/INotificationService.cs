using SIGEBI.Domain.Base;
using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Notifications;

namespace SIGEBI.Application.Interfaces;

public interface INotificationService : IBaseService<NotificationDto, SaveNotificationDto, UpdateNotificationDto>
{
    Task<OperationResult<IEnumerable<NotificationDto>>> GetByUserIdAsync(Guid userId);

    Task<OperationResult<IEnumerable<NotificationDto>>> GetUnreadByUserIdAsync(Guid userId);
}
