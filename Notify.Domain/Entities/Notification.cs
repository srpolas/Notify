using Notify.Domain.Common;
using Notify.Domain.Enums;

namespace Notify.Domain.Entities;

public class Notification : BaseEntity
{
    public int ReminderId { get; set; }
    public virtual Reminder Reminder { get; set; } = null!;
    
    public ChannelType ChannelType { get; set; }
    public NotificationStatus Status { get; set; }
    public DateTime? SentAt { get; set; }
    public int RetryCount { get; set; }
    public string? ErrorMessage { get; set; }
}
