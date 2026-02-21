using Microsoft.AspNetCore.Mvc;

namespace Notify.Web.Controllers;

public class ReminderController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Create()
    {
        return View();
    }
}
