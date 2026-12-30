using System.Net.Mail;

namespace asp_lesson_introduction.Services;

public class AuthenticationService(IConfiguration configuration)
{
    public bool ValidateCredentials(string email, string password)
    {
        return !string.IsNullOrWhiteSpace(email)
            && MailAddress.TryCreate(email, out var address)
            && address.Address == email
            && !string.IsNullOrWhiteSpace(password)
            && email == configuration["Auth:Email"]
            && password == configuration["Auth:Password"];
    }
}
