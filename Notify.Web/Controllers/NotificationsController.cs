using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notify.Domain.Entities;
using Notify.Infrastructure.Persistence;
using Notify.Infrastructure.Services;

namespace Notify.Web.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly NotifyDbContext _context;
    private readonly UserManager<User> _userManager;

    public NotificationsController(NotifyDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        
        var notifications = await _context.Notifications
            .Include(n => n.Reminder)
            .Where(n => n.Reminder.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
            
        return View(notifications);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Retry(int id)
    {
        var notification = await _context.Notifications
            .Include(n => n.Reminder)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (notification == null || notification.Reminder.UserId != _userManager.GetUserId(User))
        {
            return NotFound();
        }

        // We dispatch the specific reminder again
        var dispatcher = HttpContext.RequestServices.GetRequiredService<NotificationDispatcher>();
        await dispatcher.DispatchReminderAsync(notification.ReminderId);

        TempData["StatusMessage"] = "Notification retry triggered!";
        return RedirectToAction(nameof(Index));
    }
}
