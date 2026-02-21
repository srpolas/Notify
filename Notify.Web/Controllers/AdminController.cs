using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notify.Domain.Entities;
using Notify.Domain.Enums;
using Notify.Infrastructure.Persistence;

namespace Notify.Web.Controllers;

[Authorize(Roles = "SuperAdmin, Admin")]
public class AdminController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly NotifyDbContext _context;

    public AdminController(UserManager<User> userManager, NotifyDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public IActionResult Index()
    {
        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
            
        return View(users);
    }
}
