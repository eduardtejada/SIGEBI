namespace SIGEBI.Application.Dtos.Notifications;

public class SaveNotificationDto
{
    public Guid UserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}
