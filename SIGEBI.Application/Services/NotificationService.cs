using SIGEBI.Application.Dtos.Notifications;
using SIGEBI.Application.Interfaces;
using SIGEBI.Domain.Base;
using SIGEBI.Domain.Entities.Notifications;
using SIGEBI.Persistence.Interfaces.Notifications;

namespace SIGEBI.Application.Services;

/// <summary>
/// Implementa la lógica de negocio del módulo Notifications.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<OperationResult<IEnumerable<NotificationDto>>> GetAllAsync()
    {
        var notifications = await _notificationRepository.GetAllAsync();
        return OperationResult<IEnumerable<NotificationDto>>.Success(notifications.Select(ToDto));
    }

    public async Task<OperationResult<NotificationDto>> GetByIdAsync(Guid id)
    {
        var notification = await _notificationRepository.GetByIdAsync(id);
        if (notification is null)
        {
            return OperationResult<NotificationDto>.Failure("La notificación solicitada no existe.");
        }

        return OperationResult<NotificationDto>.Success(ToDto(notification));
    }

    public async Task<OperationResult<IEnumerable<NotificationDto>>> GetByUserIdAsync(Guid userId)
    {
        var notifications = await _notificationRepository.GetByUserIdAsync(userId);
        return OperationResult<IEnumerable<NotificationDto>>.Success(notifications.Select(ToDto));
    }

    public async Task<OperationResult<IEnumerable<NotificationDto>>> GetUnreadByUserIdAsync(Guid userId)
    {
        var notifications = await _notificationRepository.GetUnreadByUserIdAsync(userId);
        return OperationResult<IEnumerable<NotificationDto>>.Success(notifications.Select(ToDto));
    }

    public async Task<OperationResult> SaveAsync(SaveNotificationDto dto)
    {
        if (!Enum.TryParse<NotificationType>(dto.Type, true, out var type))
        {
            return OperationResult.Failure("El tipo de notificación indicado no es válido.");
        }

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = dto.UserId,
            Type = type,
            Message = dto.Message,
            SentAt = DateTime.UtcNow,
            WasRead = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        await _notificationRepository.AddAsync(notification);
        return OperationResult.Success("Notificación enviada exitosamente.");
    }

    public async Task<OperationResult> UpdateAsync(UpdateNotificationDto dto)
    {
        var notification = await _notificationRepository.GetByIdAsync(dto.Id);
        if (notification is null)
        {
            return OperationResult.Failure("La notificación solicitada no existe.");
        }

        notification.WasRead = dto.WasRead;
        notification.UpdatedAt = DateTime.UtcNow;
        notification.UpdatedBy = dto.UpdatedBy;

        await _notificationRepository.UpdateAsync(notification);
        return OperationResult.Success("Notificación actualizada exitosamente.");
    }

    public async Task<OperationResult> RemoveAsync(Guid id)
    {
        var notification = await _notificationRepository.GetByIdAsync(id);
        if (notification is null)
        {
            return OperationResult.Failure("La notificación solicitada no existe.");
        }

        await _notificationRepository.DeleteAsync(id);
        return OperationResult.Success("Notificación eliminada exitosamente.");
    }

    private static NotificationDto ToDto(Notification notification) => new()
    {
        Id = notification.Id,
        UserId = notification.UserId,
        Type = notification.Type.ToString(),
        Message = notification.Message,
        SentAt = notification.SentAt,
        WasRead = notification.WasRead,
        CreatedAt = notification.CreatedAt,
        CreatedBy = notification.CreatedBy,
        UpdatedAt = notification.UpdatedAt,
        UpdatedBy = notification.UpdatedBy
    };
}
