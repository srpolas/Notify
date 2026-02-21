using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notify.Domain.Entities;
using Notify.Infrastructure.Persistence;
using Notify.Web.Models.Account;

namespace Notify.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly NotifyDbContext _context;

    public AccountController(
        UserManager<User> userManager, 
        SignInManager<User> signInManager,
        NotifyDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                return RedirectToLocal(returnUrl);
            }
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new User { UserName = model.Email, Email = model.Email, FullName = model.FullName };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Dashboard");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userId = _userManager.GetUserId(User);
        var user = await _context.Users
            .Include(u => u.ContactInfo)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{userId}'.");
        }

        var model = new ProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            WhatsAppNumber = user.ContactInfo?.WhatsAppNumber,
            TelegramId = user.ContactInfo?.TelegramId,
            SlackId = user.ContactInfo?.SlackId,
            MessengerId = user.ContactInfo?.MessengerId,
            QuietHoursEnabled = user.ContactInfo?.QuietHoursEnabled ?? false,
            QuietHoursStart = user.ContactInfo?.QuietHoursStart ?? new TimeSpan(22, 0, 0),
            QuietHoursEnd = user.ContactInfo?.QuietHoursEnd ?? new TimeSpan(7, 0, 0)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = _userManager.GetUserId(User);
        var user = await _context.Users
            .Include(u => u.ContactInfo)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{userId}'.");
        }

        user.FullName = model.FullName;
        user.PhoneNumber = model.PhoneNumber;

        if (user.ContactInfo == null)
        {
            user.ContactInfo = new UserContact { UserId = user.Id };
            _context.UserContacts.Add(user.ContactInfo);
        }

        user.ContactInfo.WhatsAppNumber = model.WhatsAppNumber;
        user.ContactInfo.TelegramId = model.TelegramId;
        user.ContactInfo.SlackId = model.SlackId;
        user.ContactInfo.MessengerId = model.MessengerId;
        user.ContactInfo.QuietHoursEnabled = model.QuietHoursEnabled;
        user.ContactInfo.QuietHoursStart = model.QuietHoursStart;
        user.ContactInfo.QuietHoursEnd = model.QuietHoursEnd;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        await _context.SaveChangesAsync();
        await _signInManager.RefreshSignInAsync(user);
        
        TempData["StatusMessage"] = "Your profile and contact info have been updated";
        return RedirectToAction(nameof(Profile));
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        else
        {
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
