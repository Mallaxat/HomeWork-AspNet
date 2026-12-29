using System.Security.Authentication;
using asp_lesson_introduction.Dtos.User;
using asp_lesson_introduction.Exceptions;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers.Api;

[Route("api")]
[ApiController]
public class AuthenticationApiController(IAuthenticationService service) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(UserRegisterDto dto, CancellationToken ct)
    {
        try
        {
            var userDto = await service.RegisterUser(dto, ct);
            
            return Ok(userDto);
        }
        catch (ConflictException exception)
        {
            return Conflict(exception.Message);
        }
    }
    
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(UserLoginDto dto, CancellationToken ct)
    {
        try
        {
            var tokenDto = await service.GenerateAccessToken(dto, ct);

            return Ok(tokenDto);
        }
        catch (AuthenticationException exception)
        {
            return Unauthorized(exception.Message);
        }
    }
}