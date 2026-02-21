using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notify.Domain.Entities;
using Notify.Infrastructure.Persistence;

namespace Notify.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly NotifyDbContext _context;
    private readonly UserManager<User> _userManager;

    public DashboardController(NotifyDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        
        var reminders = await _context.Reminders
            .Where(r => r.UserId == userId)
            .ToListAsync();

        ViewBag.TotalReminders = reminders.Count;
        ViewBag.PendingReminders = reminders.Count(r => !r.IsConfirmed);
        ViewBag.ConfirmedReminders = reminders.Count(r => r.IsConfirmed);
        
        return View();
    }
}
