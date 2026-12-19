using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"]!,

        ValidateAudience = true,
        ValidAudience = builder.Configuration["JWT:Audience"]!,

        ValidateLifetime = true,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!)),

        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/auth/token", ([FromBody] TokenRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Email) ||
        !MailAddress.TryCreate(request.Email, out var address) ||
        address.Address != request.Email ||
        !request.Email.Contains('.'))
    {
        return Results.BadRequest(new { error = "Укажите корректный email." });
    }

    List<Claim> claims =
    [
        new(ClaimTypes.Email, request.Email)
    ];

    var jwt = new JwtSecurityToken(
        issuer: app.Configuration["JWT:Issuer"]!,
        audience: app.Configuration["JWT:Audience"]!,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(
            int.Parse(app.Configuration["JWT:LifetimeMinutes"]!)),
        signingCredentials: new SigningCredentials(
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(app.Configuration["JWT:Key"]!)),
            SecurityAlgorithms.HmacSha256)
    );

    var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);

    return Results.Ok(new { token = encodedJwt });
}).AllowAnonymous();

app.MapGet("/api/auth/claims", [Authorize] (HttpContext context) =>
{
    var claims = context.User.Claims.Select(claim => new
    {
        type = claim.Type,
        value = claim.Value
    });

    return Results.Ok(claims);
});

app.Run();

public class TokenRequest
{
    public string? Email { get; set; }
}
