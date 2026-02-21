using Notify.Domain.Enums;

namespace Notify.Infrastructure.Services.NotificationSenders;

public interface INotificationSender
{
    ChannelType ChannelType { get; }
    Task<bool> SendAsync(string recipient, string subject, string body);
}
