using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Notify.Domain.Enums;
using Notify.Infrastructure.Persistence;

namespace Notify.Infrastructure.Services.NotificationSenders;

public class TelegramBotSender : INotificationSender
{
    private readonly NotifyDbContext _context;
    private readonly ILogger<TelegramBotSender> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public TelegramBotSender(NotifyDbContext context, ILogger<TelegramBotSender> logger, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public ChannelType ChannelType => ChannelType.Telegram;

    public async Task<bool> SendAsync(string recipient, string subject, string body)
    {
        var settings = await _context.SystemSettings
            .Where(s => s.GroupName == "Telegram")
            .ToListAsync();

        var botToken = settings.FirstOrDefault(s => s.SettingKey == "TelegramBotToken")?.SettingValue;

        if (string.IsNullOrEmpty(botToken) || string.IsNullOrEmpty(recipient))
        {
            _logger.LogWarning("Telegram settings or recipient missing. Falling back to mock logging.");
            _logger.LogInformation($"[MOCK TELEGRAM] To: {recipient}, Message: {subject} - {body}");
            return true;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            var url = $"https://api.telegram.org/bot{botToken}/sendMessage";
            
            var payload = new
            {
                chat_id = recipient,
                text = $"* {subject} *\n\n{body}",
                parse_mode = "Markdown"
            };

            var response = await client.PostAsJsonAsync(url, payload);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation($"Telegram message sent to {recipient}");
                return true;
            }

            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError($"Telegram API error: {response.StatusCode} - {error}");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send Telegram message");
            return false;
        }
    }
}
