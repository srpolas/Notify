namespace Notify.Domain.Entities;

public class UserContact
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public virtual User User { get; set; } = null!;
    
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? TelegramId { get; set; }
    public string? SlackId { get; set; }
    public string? MessengerId { get; set; }

    public bool QuietHoursEnabled { get; set; }
    public TimeSpan QuietHoursStart { get; set; } = new TimeSpan(22, 0, 0); // Default 10 PM
    public TimeSpan QuietHoursEnd { get; set; } = new TimeSpan(7, 0, 0);   // Default 7 AM
}
