using asp_lesson_introduction.Dtos.User;

namespace asp_lesson_introduction.Services;

public interface IAuthenticationService
{
    Task<UserDto> RegisterUser(UserRegisterDto dto, CancellationToken ct);

    Task<TokenDto> GenerateAccessToken(UserLoginDto dto, CancellationToken ct);

    Task ApplyCookieAuthentication(UserLoginDto dto, HttpContext context, CancellationToken ct);
    
    Task LogoutUser(HttpContext context, CancellationToken ct);
}