using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notify.Domain.Entities;
using Notify.Domain.Enums;
using Notify.Infrastructure.Persistence;
using Notify.Web.Models;

namespace Notify.Web.Controllers;

[Authorize]
public class ReminderController : Controller
{
    private readonly NotifyDbContext _context;
    private readonly UserManager<User> _userManager;

    public ReminderController(NotifyDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var reminders = await _context.Reminders
            .Include(r => r.SelectedChannels)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
            
        return View(reminders);
    }

    public IActionResult Create()
    {
        var model = new ReminderViewModel
        {
            Channels = Enum.GetValues(typeof(ChannelType))
                .Cast<ChannelType>()
                .Select(c => new ChannelSelectionViewModel 
                { 
                    Type = c, 
                    DisplayName = c.ToString(),
                    IsSelected = c == ChannelType.Email // Default to email
                }).ToList()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReminderViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        var reminder = new Reminder
        {
            Title = model.Title,
            Reason = model.Reason,
            StartTime = model.StartTime,
            Frequency = model.Frequency,
            UserId = userId,
            IsConfirmed = false
        };

        foreach (var channel in model.Channels.Where(c => c.IsSelected))
        {
            reminder.SelectedChannels.Add(new NotificationChannel
            {
                Type = channel.Type,
                IsEnabled = true
            });
        }

        _context.Reminders.Add(reminder);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User);
        var reminder = await _context.Reminders
            .Include(r => r.SelectedChannels)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reminder == null)
        {
            return NotFound();
        }

        var model = new ReminderViewModel
        {
            Title = reminder.Title,
            Reason = reminder.Reason,
            StartTime = reminder.StartTime,
            Frequency = reminder.Frequency,
            Channels = Enum.GetValues(typeof(ChannelType))
                .Cast<ChannelType>()
                .Select(c => new ChannelSelectionViewModel
                {
                    Type = c,
                    DisplayName = c.ToString(),
                    IsSelected = reminder.SelectedChannels.Any(sc => sc.Type == c)
                }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReminderViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = _userManager.GetUserId(User);
        var reminder = await _context.Reminders
            .Include(r => r.SelectedChannels)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reminder == null)
        {
            return NotFound();
        }

        reminder.Title = model.Title;
        reminder.Reason = model.Reason;
        reminder.StartTime = model.StartTime;
        reminder.Frequency = model.Frequency;

        // Update Channels
        _context.NotificationChannels.RemoveRange(reminder.SelectedChannels);
        
        foreach (var channel in model.Channels.Where(c => c.IsSelected))
        {
            reminder.SelectedChannels.Add(new NotificationChannel
            {
                Type = channel.Type,
                IsEnabled = true
            });
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        var reminder = await _context.Reminders.FindAsync(id);
        if (reminder == null || reminder.UserId != _userManager.GetUserId(User))
        {
            return NotFound();
        }

        reminder.IsConfirmed = true;
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Reminder confirmed! Notifications stopped.";

        return RedirectToAction("Index", "Dashboard");
    }
}
