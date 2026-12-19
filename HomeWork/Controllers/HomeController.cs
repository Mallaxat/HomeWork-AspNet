using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookieHomeWork.Controllers;

public class HomeController : Controller
{
    [HttpGet("/")]
    public IActionResult Index()
    {
        return RedirectToAction(nameof(Claims));
    }

    [Authorize]
    [HttpGet("/auth/claims")]
    public IActionResult Claims()
    {
        return View("ClaimsView", HttpContext.User.Claims.ToList());
    }
}
