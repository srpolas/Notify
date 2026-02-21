using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Notify.Domain.Enums;
using Notify.Infrastructure.Persistence;

namespace Notify.Infrastructure.Services.NotificationSenders;

public class SmtpEmailSender : INotificationSender
{
    private readonly NotifyDbContext _context;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(NotifyDbContext context, ILogger<SmtpEmailSender> logger)
    {
        _context = context;
        _logger = logger;
    }

    public ChannelType ChannelType => ChannelType.Email;

    public async Task<bool> SendAsync(string recipient, string subject, string body)
    {
        var settings = await _context.SystemSettings
            .Where(s => s.GroupName == "SMTP")
            .ToListAsync();

        var host = settings.FirstOrDefault(s => s.SettingKey == "SmtpHost")?.SettingValue;
        var portStr = settings.FirstOrDefault(s => s.SettingKey == "SmtpPort")?.SettingValue;
        var user = settings.FirstOrDefault(s => s.SettingKey == "SmtpUser")?.SettingValue;
        var pass = settings.FirstOrDefault(s => s.SettingKey == "SmtpPass")?.SettingValue;
        var from = settings.FirstOrDefault(s => s.SettingKey == "SmtpFromEmail")?.SettingValue;

        if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            _logger.LogWarning("SMTP settings not configured. Falling back to mock logging.");
            _logger.LogInformation($"[MOCK EMAIL] To: {recipient}, Subject: {subject}");
            return true;
        }

        try
        {
            using var client = new SmtpClient(host, int.TryParse(portStr, out var p) ? p : 587)
            {
                Credentials = new NetworkCredential(user, pass),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(from ?? user),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(recipient);

            await client.SendMailAsync(mailMessage);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send SMTP email");
            return false;
        }
    }
}
