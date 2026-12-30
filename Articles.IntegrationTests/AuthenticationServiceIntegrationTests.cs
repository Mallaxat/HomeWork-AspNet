using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Articles.IntegrationTests;

public class AuthenticationServiceIntegrationTests : IDisposable
{
    private const string Email = "integration@example.com";
    private const string Password = "IntegrationPassword123!";
    private const string Issuer = "integration-test-issuer";
    private const string Audience = "integration-test-audience";
    private const string Key = "integration-tests-only-jwt-secret-key-1234567890";
    private const int LifetimeMinutes = 20;

    private readonly ServiceProvider _serviceProvider;

    public AuthenticationServiceIntegrationTests()
    {
        var settings = new Dictionary<string, string?>
        {
            ["Auth:Email"] = Email,
            ["Auth:Password"] = Password,
            ["JWT:Issuer"] = Issuer,
            ["JWT:Audience"] = Audience,
            ["JWT:Key"] = Key,
            ["JWT:LifetimeMinutes"] = LifetimeMinutes.ToString()
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddScoped<AuthenticationService>();
        _serviceProvider = services.BuildServiceProvider();
    }

    [Fact]
    public void ValidateCredentials_ValidEmailAndPassword_ReturnsTrue()
    {
        // Arrange
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuthenticationService>();

        // Act
        var result = service.ValidateCredentials(Email, Password);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void ValidateCredentials_WrongPassword_ReturnsFalse()
    {
        // Arrange
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuthenticationService>();

        // Act
        var result = service.ValidateCredentials(Email, "wrong-password");

        // Assert
        Assert.False(result);
        Assert.Null(service.GenerateAccessToken(Email, "wrong-password"));
    }

    [Fact]
    public void ValidateCredentials_UnknownEmail_ReturnsFalse()
    {
        // Arrange
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuthenticationService>();

        // Act
        var result = service.ValidateCredentials("unknown@example.com", Password);

        // Assert
        Assert.False(result);
        Assert.Null(service.GenerateAccessToken("unknown@example.com", Password));
    }

    [Theory]
    [InlineData("", Password)]
    [InlineData("invalid-email", Password)]
    [InlineData(Email, "")]
    [InlineData(null, Password)]
    public void ValidateCredentials_InvalidInput_ReturnsFalse(string? email, string? password)
    {
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuthenticationService>();

        Assert.False(service.ValidateCredentials(email, password));
        Assert.Null(service.GenerateAccessToken(email, password));
    }

    [Fact]
    public void GenerateAccessToken_ValidCredentials_ReturnsSignedJwtWithExpectedClaims()
    {
        // Arrange
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuthenticationService>();
        var before = DateTime.UtcNow;

        // Act
        var result = service.GenerateAccessToken(Email, Password);

        // Assert
        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        var handler = new JwtSecurityTokenHandler();
        var principal = handler.ValidateToken(result.Token, new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = Issuer,
            ValidateAudience = true,
            ValidAudience = Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)),
            ClockSkew = TimeSpan.Zero
        }, out var validatedToken);

        var jwt = Assert.IsType<JwtSecurityToken>(validatedToken);
        Assert.Equal(Issuer, jwt.Issuer);
        Assert.Contains(Audience, jwt.Audiences);
        Assert.Equal(Email, principal.FindFirst(ClaimTypes.Email)?.Value);
        Assert.True(principal.Identity?.IsAuthenticated);
        Assert.InRange(result.ExpiresAtUtc, before.AddMinutes(LifetimeMinutes),
            DateTime.UtcNow.AddMinutes(LifetimeMinutes));
        Assert.True(Math.Abs((jwt.ValidTo - result.ExpiresAtUtc).TotalSeconds) < 1);
    }

    [Fact]
    public void GenerateAccessToken_WrongKey_DoesNotValidate()
    {
        // Arrange
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuthenticationService>();
        var token = service.GenerateAccessToken(Email, Password)!.Token;
        var otherKey = Encoding.UTF8.GetBytes("other-integration-test-key-12345678901234567890");

        // Act + Assert
        Assert.ThrowsAny<SecurityTokenException>(() =>
            new JwtSecurityTokenHandler().ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = Issuer,
                ValidateAudience = true,
                ValidAudience = Audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(otherKey),
                ClockSkew = TimeSpan.Zero
            }, out _));
    }

    [Fact]
    public void GenerateMvcAuthenticationPrincipal_CorrectCredentials_ReturnsAuthenticatedPrincipal()
    {
        // Arrange
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuthenticationService>();

        // Act
        var principal = service.GenerateMvcAuthenticationPrincipal(Email, Password);

        // Assert
        Assert.NotNull(principal);
        Assert.True(principal.Identity?.IsAuthenticated);
        Assert.Equal(CookieAuthenticationDefaults.AuthenticationScheme, principal.Identity?.AuthenticationType);
        Assert.Equal(Email, principal.FindFirst(ClaimTypes.Email)?.Value);
    }

    [Fact]
    public void GenerateMvcAuthenticationPrincipal_InvalidCredentials_ReturnsNull()
    {
        using var scope = _serviceProvider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<AuthenticationService>();

        Assert.Null(service.GenerateMvcAuthenticationPrincipal(Email, "wrong-password"));
    }

    public void Dispose()
    {
        _serviceProvider.Dispose();
    }
}
