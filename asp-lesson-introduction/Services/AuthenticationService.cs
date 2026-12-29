using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using asp_lesson_introduction.Configurations;
using asp_lesson_introduction.Dtos.User;
using asp_lesson_introduction.Exceptions;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace asp_lesson_introduction.Services;

public class AuthenticationService(
    IUserRepository userRepository, IOptions<JwtConfiguration> jwtConfigurationOptions, IPasswordHasher passwordHasher
) : IAuthenticationService {
    
    private readonly JwtConfiguration _jwtConfiguration = jwtConfigurationOptions.Value;
    
    public async Task<UserDto> RegisterUser(UserRegisterDto dto, CancellationToken ct)
    {
        if (await userRepository.ExistsByUsername(dto.Username, ct))
        {
            throw new ConflictException("User with that username already exists");
        }

        var user = await userRepository.Insert(dto.ToModel(passwordHasher), ct);
        
        return user.ToDto();
    }

    public async Task<TokenDto> GenerateAccessToken(UserLoginDto dto, CancellationToken ct)
    {
        var claims = await AuthenticateUser(dto, ct);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtConfiguration.LifetimeMinutes);
        var token = new JwtSecurityToken(
            issuer: _jwtConfiguration.Issuer,
            audience: _jwtConfiguration.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(_jwtConfiguration.SigningKey, SecurityAlgorithms.HmacSha256)
        );
        var encodedToken = new JwtSecurityTokenHandler().WriteToken(token);
        
        return new TokenDto(encodedToken, expiresAt);
    }

    public async Task ApplyCookieAuthentication(UserLoginDto dto, HttpContext context, CancellationToken ct)
    {
        var claims = await AuthenticateUser(dto, ct);
        const string authenticationScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        var identity = new ClaimsIdentity(claims, authenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await context.SignInAsync(authenticationScheme, principal);
    }

    public async Task LogoutUser(HttpContext context, CancellationToken ct)
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    private async Task<List<Claim>> AuthenticateUser(UserLoginDto dto, CancellationToken ct)
    {
        var user = await userRepository.FindByUsername(dto.Username, ct);

        if (user is null || !passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
        {
            throw new AuthenticationException("Invalid username or password");
        }

        return [
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, Enum.GetName(user.Role)!)
        ];
    }
}