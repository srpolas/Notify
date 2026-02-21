namespace Notify.Domain.Enums;

public enum NotificationStatus
{
    Pending = 1,
    Sent = 2,
    Failed = 3,
    Retrying = 4,
    Cancelled = 5
}
