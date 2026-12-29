using BCryptNet;

namespace asp_lesson_introduction.Security;

public class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 8;
    
    public string HashPassword(string password)
    {
        return BCrypt.HashPassword(password, WorkFactor);
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        return BCrypt.Verify(password, hashedPassword);
    }
}