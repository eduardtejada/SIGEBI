using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Notifications;

public enum NotificationType
{
    UpcomingDue,
    PenaltyGenerated,
    LoanConfirmed,
    PenaltyResolved
}

public class Notification : AuditEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public NotificationType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool WasRead { get; set; }
}
