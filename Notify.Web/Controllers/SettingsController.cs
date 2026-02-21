using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notify.Domain.Entities;
using Notify.Infrastructure.Persistence;
using Notify.Web.Models.Admin;

namespace Notify.Web.Controllers;

[Authorize(Roles = "SuperAdmin")]
public class SettingsController : Controller
{
    private readonly NotifyDbContext _context;

    public SettingsController(NotifyDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var settings = await _context.SystemSettings.ToListAsync();
        
        var model = new ProviderSettingsViewModel
        {
            SmtpHost = settings.FirstOrDefault(s => s.SettingKey == "SmtpHost")?.SettingValue ?? string.Empty,
            SmtpPort = int.TryParse(settings.FirstOrDefault(s => s.SettingKey == "SmtpPort")?.SettingValue, out var port) ? port : 587,
            SmtpUser = settings.FirstOrDefault(s => s.SettingKey == "SmtpUser")?.SettingValue ?? string.Empty,
            SmtpPass = settings.FirstOrDefault(s => s.SettingKey == "SmtpPass")?.SettingValue ?? string.Empty,
            SmtpFromEmail = settings.FirstOrDefault(s => s.SettingKey == "SmtpFromEmail")?.SettingValue ?? string.Empty,
            
            TwilioSid = settings.FirstOrDefault(s => s.SettingKey == "TwilioSid")?.SettingValue ?? string.Empty,
            TwilioToken = settings.FirstOrDefault(s => s.SettingKey == "TwilioToken")?.SettingValue ?? string.Empty,
            TwilioFromNumber = settings.FirstOrDefault(s => s.SettingKey == "TwilioFromNumber")?.SettingValue ?? string.Empty,
            
            TelegramBotToken = settings.FirstOrDefault(s => s.SettingKey == "TelegramBotToken")?.SettingValue ?? string.Empty
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(ProviderSettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var settingsToUpdate = new Dictionary<string, (string Value, string Group)>
        {
            { "SmtpHost", (model.SmtpHost, "SMTP") },
            { "SmtpPort", (model.SmtpPort.ToString(), "SMTP") },
            { "SmtpUser", (model.SmtpUser, "SMTP") },
            { "SmtpPass", (model.SmtpPass, "SMTP") },
            { "SmtpFromEmail", (model.SmtpFromEmail, "SMTP") },
            
            { "TwilioSid", (model.TwilioSid, "Twilio") },
            { "TwilioToken", (model.TwilioToken, "Twilio") },
            { "TwilioFromNumber", (model.TwilioFromNumber, "Twilio") },
            
            { "TelegramBotToken", (model.TelegramBotToken, "Telegram") }
        };

        foreach (var item in settingsToUpdate)
        {
            var setting = await _context.SystemSettings.FirstOrDefaultAsync(s => s.SettingKey == item.Key);
            if (setting == null)
            {
                setting = new SystemSetting
                {
                    SettingKey = item.Key,
                    SettingValue = item.Value.Value,
                    GroupName = item.Value.Group
                };
                _context.SystemSettings.Add(setting);
            }
            else
            {
                setting.SettingValue = item.Value.Value;
                setting.GroupName = item.Value.Group;
                setting.LastModifiedAt = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Provider settings updated successfully";
        
        return RedirectToAction(nameof(Index));
    }
}
