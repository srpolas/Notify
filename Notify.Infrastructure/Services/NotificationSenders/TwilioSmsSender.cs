using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Notify.Domain.Enums;
using Notify.Infrastructure.Persistence;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Notify.Infrastructure.Services.NotificationSenders;

public class TwilioSmsSender : INotificationSender
{
    private readonly NotifyDbContext _context;
    private readonly ILogger<TwilioSmsSender> _logger;

    public TwilioSmsSender(NotifyDbContext context, ILogger<TwilioSmsSender> logger)
    {
        _context = context;
        _logger = logger;
    }

    public ChannelType ChannelType => ChannelType.Sms;

    public async Task<bool> SendAsync(string recipient, string subject, string body)
    {
        var settings = await _context.SystemSettings
            .Where(s => s.GroupName == "Twilio")
            .ToListAsync();

        var sid = settings.FirstOrDefault(s => s.SettingKey == "TwilioSid")?.SettingValue;
        var token = settings.FirstOrDefault(s => s.SettingKey == "TwilioToken")?.SettingValue;
        var fromNumber = settings.FirstOrDefault(s => s.SettingKey == "TwilioFromNumber")?.SettingValue;

        if (string.IsNullOrEmpty(sid) || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(fromNumber))
        {
            _logger.LogWarning("Twilio settings not configured. Falling back to mock logging.");
            _logger.LogInformation($"[MOCK SMS] To: {recipient}, Message: {subject} - {body}");
            return true;
        }

        try
        {
            TwilioClient.Init(sid, token);

            var message = await MessageResource.CreateAsync(
                body: $"{subject}: {body}",
                from: new PhoneNumber(fromNumber),
                to: new PhoneNumber(recipient)
            );

            _logger.LogInformation($"Twilio SMS sent to {recipient}. SID: {message.Sid}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send Twilio SMS to {recipient}");
            return false;
        }
    }
}
