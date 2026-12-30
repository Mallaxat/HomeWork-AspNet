using asp_lesson_introduction.Services;
using asp_lesson_introduction.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuthenticationService = asp_lesson_introduction.Services.AuthenticationService;

namespace asp_lesson_introduction.Controllers;

[Route("account")]
public class AccountController(AuthenticationService authenticationService) : Controller
{
    [AllowAnonymous]
    [HttpGet("login")]
    public IActionResult LoginPage()
    {
        return View("Login", new LoginViewModel());
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Login", model);
        }

        var principal = authenticationService.GenerateMvcAuthenticationPrincipal(model.Email, model.Password);
        if (principal is null)
        {
            model.ErrorMessage = "Неверный email или пароль";
            return View("Login", model);
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });

        return RedirectToAction("Index", "Articles");
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(LoginPage));
    }
}
