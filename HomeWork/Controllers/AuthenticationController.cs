using CookieHomeWork.Dto;
using CookieHomeWork.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookieHomeWork.Controllers;

[Route("auth")]
public class AuthenticationController : Controller
{
    private readonly IAuthenticationService _service;

    public AuthenticationController(IAuthenticationService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpGet("login")]
    public IActionResult LoginPage()
    {
        return View("LoginView", new LoginDto());
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginDto dto, [FromQuery] string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            return View("LoginView", dto);
        }

        await _service.Login(dto.Email, HttpContext);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Claims", "Home");
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _service.Logout(HttpContext);
        return RedirectToAction(nameof(LoginPage));
    }
}
