using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace asp_lesson_introduction.Configurations;

public class JwtConfiguration
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public int LifetimeMinutes { get; set; }
    
    public SymmetricSecurityKey SigningKey => new(Encoding.UTF8.GetBytes(SecretKey));
}