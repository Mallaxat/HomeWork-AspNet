using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using asp_lesson_introduction.DTO;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace asp_lesson_introduction.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IConfiguration configuration, AuthenticationService authenticationService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("token")]
    public IActionResult Token([FromBody] TokenRequestDto dto)
    {
        if (!authenticationService.ValidateCredentials(dto.Email, dto.Password))
        {
            return Unauthorized();
        }

        List<Claim> claims =
        [
            new(ClaimTypes.Email, dto.Email)
        ];

        var expires = DateTime.UtcNow.AddMinutes(
            int.Parse(configuration["JWT:LifetimeMinutes"]!));

        var jwt = new JwtSecurityToken(
            issuer: configuration["JWT:Issuer"]!,
            audience: configuration["JWT:Audience"]!,
            claims: claims,
            expires: expires,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration["JWT:Key"]!)),
                SecurityAlgorithms.HmacSha256)
        );

        var token = new JwtSecurityTokenHandler().WriteToken(jwt);
        return Ok(new { token, expiresAtUtc = expires });
    }
}
