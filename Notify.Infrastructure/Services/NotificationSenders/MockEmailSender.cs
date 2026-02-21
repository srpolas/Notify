using Microsoft.Extensions.Logging;
using Notify.Domain.Enums;

namespace Notify.Infrastructure.Services.NotificationSenders;

public class MockEmailSender : INotificationSender
{
    private readonly ILogger<MockEmailSender> _logger;

    public MockEmailSender(ILogger<MockEmailSender> logger)
    {
        _logger = logger;
    }

    public ChannelType ChannelType => ChannelType.Email;

    public Task<bool> SendAsync(string recipient, string subject, string body)
    {
        _logger.LogInformation($"[MOCK EMAIL] Sending to {recipient}. Subject: {subject}. Body: {body}");
        return Task.FromResult(true);
    }
}
