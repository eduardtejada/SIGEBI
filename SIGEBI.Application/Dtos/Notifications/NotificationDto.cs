namespace SIGEBI.Application.Dtos.Notifications;

public class NotificationDto : DtoBase
{
    public Guid UserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool WasRead { get; set; }
}
