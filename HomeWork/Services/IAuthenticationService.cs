namespace CookieHomeWork.Services;

public interface IAuthenticationService
{
    Task Login(string email, HttpContext context);
    Task Logout(HttpContext context);
}
