namespace SIGEBI.Application.Dtos.Notifications;


public class UpdateNotificationDto
{
    public Guid Id { get; set; }
    public bool WasRead { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
}
