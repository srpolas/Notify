using Microsoft.Extensions.Logging;
using Notify.Domain.Enums;

namespace Notify.Infrastructure.Services.NotificationSenders;

public class MockSmsSender : INotificationSender
{
    private readonly ILogger<MockSmsSender> _logger;

    public MockSmsSender(ILogger<MockSmsSender> logger)
    {
        _logger = logger;
    }

    public ChannelType ChannelType => ChannelType.Sms;

    public Task<bool> SendAsync(string recipient, string subject, string body)
    {
        _logger.LogInformation($"[MOCK SMS] Sending to {recipient}. Message: {subject} - {body}");
        return Task.FromResult(true);
    }
}
