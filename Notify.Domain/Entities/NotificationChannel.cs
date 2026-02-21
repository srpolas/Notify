using Notify.Domain.Enums;

namespace Notify.Domain.Entities;

public class NotificationChannel
{
    public int Id { get; set; }
    public int ReminderId { get; set; }
    public ChannelType Type { get; set; }
    public bool IsEnabled { get; set; } = true;
}
