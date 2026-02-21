using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Notify.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Notify.Web.Pages
{
    public class LandingModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        public LandingModel(SignInManager<User> signInManager)
        {
            _signInManager = signInManager;
        }

        public IActionResult OnGet()
        {
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return Page();
        }
    }
}
