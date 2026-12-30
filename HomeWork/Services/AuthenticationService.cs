using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using asp_lesson_introduction.DTO;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.IdentityModel.Tokens;

namespace asp_lesson_introduction.Services;

public class AuthenticationService(IConfiguration configuration)
{
    public bool ValidateCredentials(string? email, string? password)
    {
        return !string.IsNullOrWhiteSpace(email)
            && MailAddress.TryCreate(email, out var address)
            && address.Address == email
            && !string.IsNullOrWhiteSpace(password)
            && email == configuration["Auth:Email"]
            && password == configuration["Auth:Password"];
    }

    public TokenDto? GenerateAccessToken(string? email, string? password)
    {
        if (!ValidateCredentials(email, password))
        {
            return null;
        }

        List<Claim> claims =
        [
            new(ClaimTypes.Email, email!)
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

        return new TokenDto(new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }

    public ClaimsPrincipal? GenerateMvcAuthenticationPrincipal(string? email, string? password)
    {
        if (!ValidateCredentials(email, password))
        {
            return null;
        }

        List<Claim> claims =
        [
            new(ClaimTypes.Email, email!)
        ];
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }
}
