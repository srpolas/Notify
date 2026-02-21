using Notify.Domain.Common;
using Notify.Domain.Enums;

namespace Notify.Domain.Entities;

public class Reminder : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public ReminderFrequency Frequency { get; set; }
    public bool IsConfirmed { get; set; }
    
    public string UserId { get; set; } = string.Empty;
    public virtual User User { get; set; } = null!;
    
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public virtual ICollection<NotificationChannel> SelectedChannels { get; set; } = new List<NotificationChannel>();
}
