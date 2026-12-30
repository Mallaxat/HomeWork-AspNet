using asp_lesson_introduction.DTO;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace asp_lesson_introduction.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthenticationService authenticationService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("token")]
    public IActionResult Token([FromBody] TokenRequestDto dto)
    {
        var result = authenticationService.GenerateAccessToken(dto.Email, dto.Password);
        if (result is null)
        {
            return Unauthorized();
        }

        return Ok(new { token = result.Token, expiresAtUtc = result.ExpiresAtUtc });
    }
}
