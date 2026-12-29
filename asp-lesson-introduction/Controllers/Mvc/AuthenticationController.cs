using System.Security.Authentication;
using asp_lesson_introduction.Dtos.User;
using asp_lesson_introduction.Exceptions;
using asp_lesson_introduction.Services;
using asp_lesson_introduction.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers.Mvc;

public class AuthenticationController(IAuthenticationService service) : Controller
{
    [AllowAnonymous]
    [HttpGet("register")]
    public IActionResult RegisterPage()
    {
        return View("RegisterView", new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromForm] RegisterViewModel vm, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View("RegisterView", vm);
        }

        if (vm.Password != vm.ConfirmPassword)
        {
            vm.ErrorMessage = "Пароли не совпадают";
            
            return View("RegisterView", vm);
        }
    
        try
        {
            await service.RegisterUser(new UserRegisterDto(vm.Username, vm.Password), ct);
        
            return RedirectToAction("LoginPage");
        }
        catch (ConflictException)
        {
            vm.ErrorMessage = "Пользователь с таким логином уже существует";
            
            return View("RegisterView", vm);
        }
    }
    
    [AllowAnonymous]
    [HttpGet("login")]
    public IActionResult LoginPage()
    {
        return View("LoginView", new LoginViewModel());
    }
    
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromForm] LoginViewModel dto, [FromQuery] string? returnUrl, CancellationToken ct
    ) {
        if (!ModelState.IsValid)
        {
            return View("LoginView", dto);
        }

        try
        {
            await service.ApplyCookieAuthentication(new UserLoginDto(dto.Username, dto.Password), HttpContext, ct);

            if (returnUrl is not null)
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Book");
        }
        catch (AuthenticationException)
        {
            dto.ErrorMessage = "Неправильный логин или пароль";
            
            return View("LoginView", dto);
        }
    }    
    
    [AllowAnonymous]
    [HttpGet("accessdenied")]
    public IActionResult AccessDeniedPage()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        
        return View("AccessDeniedView");
    }

    [HttpPost("logout")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        await service.LogoutUser(HttpContext, ct);
        
        return RedirectToAction("LoginPage");
    }
}