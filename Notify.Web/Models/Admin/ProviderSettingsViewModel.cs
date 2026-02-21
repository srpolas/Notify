using System.ComponentModel.DataAnnotations;

namespace Notify.Web.Models.Admin;

public class ProviderSettingsViewModel
{
    // SMTP Settings
    [Display(Name = "SMTP Host")]
    public string SmtpHost { get; set; } = string.Empty;

    [Display(Name = "SMTP Port")]
    public int SmtpPort { get; set; } = 587;

    [Display(Name = "SMTP Username")]
    public string SmtpUser { get; set; } = string.Empty;

    [Display(Name = "SMTP Password")]
    [DataType(DataType.Password)]
    public string SmtpPass { get; set; } = string.Empty;

    [Display(Name = "From Email")]
    [EmailAddress]
    public string SmtpFromEmail { get; set; } = string.Empty;

    // Twilio Settings
    [Display(Name = "Twilio Account SID")]
    public string TwilioSid { get; set; } = string.Empty;

    [Display(Name = "Twilio Auth Token")]
    [DataType(DataType.Password)]
    public string TwilioToken { get; set; } = string.Empty;

    [Display(Name = "Twilio From Number")]
    public string TwilioFromNumber { get; set; } = string.Empty;

    // Telegram Settings
    [Display(Name = "Telegram Bot Token")]
    [DataType(DataType.Password)]
    public string TelegramBotToken { get; set; } = string.Empty;
}
