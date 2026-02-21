using Microsoft.Extensions.Logging;
using Notify.Domain.Entities;
using Notify.Domain.Enums;
using Notify.Infrastructure.Persistence;
using Notify.Infrastructure.Services.NotificationSenders;
using Microsoft.EntityFrameworkCore;

namespace Notify.Infrastructure.Services;

public class NotificationDispatcher
{
    private readonly IEnumerable<INotificationSender> _senders;
    private readonly NotifyDbContext _context;
    private readonly ILogger<NotificationDispatcher> _logger;

    public NotificationDispatcher(
        IEnumerable<INotificationSender> senders, 
        NotifyDbContext context,
        ILogger<NotificationDispatcher> logger)
    {
        _senders = senders;
        _context = context;
        _logger = logger;
    }

    public async Task DispatchReminderAsync(int reminderId)
    {
        var reminder = await _context.Reminders
            .Include(r => r.User)
            .ThenInclude(u => u.ContactInfo)
            .Include(r => r.SelectedChannels)
            .FirstOrDefaultAsync(r => r.Id == reminderId);

        if (reminder == null || reminder.IsConfirmed)
        {
            return;
        }

        foreach (var channel in reminder.SelectedChannels.Where(c => c.IsEnabled))
        {
            var sender = _senders.FirstOrDefault(s => s.ChannelType == channel.Type);
            if (sender == null)
            {
                _logger.LogWarning($"No sender implemented for channel type: {channel.Type}");
                continue;
            }

            if (IsWithinQuietHours(reminder.User))
            {
                _logger.LogInformation($"Skipped notification for user {reminder.User.Email} (Quiet Hours)");
                continue;
            }

            string recipient = GetRecipientForChannel(reminder.User, channel.Type);
            if (string.IsNullOrEmpty(recipient))
            {
                _logger.LogWarning($"Missing contact info for user {reminder.User.Email} on channel {channel.Type}");
                continue;
            }

            var notification = new Notification
            {
                ReminderId = reminder.Id,
                ChannelType = channel.Type,
                Status = NotificationStatus.Pending
            };

            try
            {
                bool success = await sender.SendAsync(recipient, reminder.Title, reminder.Reason);
                notification.Status = success ? NotificationStatus.Sent : NotificationStatus.Failed;
                notification.SentAt = success ? DateTime.UtcNow : null;
                if (!success) notification.ErrorMessage = "Sender returned false";
            }
            catch (Exception ex)
            {
                notification.Status = NotificationStatus.Failed;
                notification.ErrorMessage = ex.Message;
                _logger.LogError(ex, $"Failed to send notification via {channel.Type}");
            }

            _context.Notifications.Add(notification);
        }

        await _context.SaveChangesAsync();
    }

    private string GetRecipientForChannel(User user, ChannelType type)
    {
        return type switch
        {
            ChannelType.Email => user.Email ?? string.Empty,
            ChannelType.Sms => user.PhoneNumber ?? string.Empty,
            ChannelType.WhatsApp => user.ContactInfo?.WhatsAppNumber ?? string.Empty,
            ChannelType.Telegram => user.ContactInfo?.TelegramId ?? string.Empty,
            ChannelType.Slack => user.ContactInfo?.SlackId ?? string.Empty,
            ChannelType.Messenger => user.ContactInfo?.MessengerId ?? string.Empty,
            _ => string.Empty
        };
    }

    private bool IsWithinQuietHours(User user)
    {
        if (user.ContactInfo == null || !user.ContactInfo.QuietHoursEnabled)
        {
            return false;
        }

        var now = DateTime.Now.TimeOfDay;
        var start = user.ContactInfo.QuietHoursStart;
        var end = user.ContactInfo.QuietHoursEnd;

        if (start <= end)
        {
            return now >= start && now <= end;
        }
        else
        {
            // Crosses midnight (e.g., 22:00 to 07:00)
            return now >= start || now <= end;
        }
    }
}
