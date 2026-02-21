using System.ComponentModel.DataAnnotations;

namespace Notify.Web.Models.Account;

public class ProfileViewModel
{
    [Required]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Address")]
    public string? Address { get; set; }

    [Display(Name = "WhatsApp Number")]
    public string? WhatsAppNumber { get; set; }

    [Display(Name = "Telegram ID")]
    public string? TelegramId { get; set; }

    [Display(Name = "Slack ID")]
    public string? SlackId { get; set; }

    [Display(Name = "Messenger ID")]
    public string? MessengerId { get; set; }

    [Display(Name = "Enable Quiet Hours")]
    public bool QuietHoursEnabled { get; set; }

    [Display(Name = "Quiet Hours Start")]
    public TimeSpan QuietHoursStart { get; set; }

    [Display(Name = "Quiet Hours End")]
    public TimeSpan QuietHoursEnd { get; set; }
}
