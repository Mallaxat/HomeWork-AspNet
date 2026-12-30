using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Moq;

namespace Articles.Tests.Unit;

public class AuthenticationServiceTests
{
    private const string Email = "test@example.com";
    private const string Password = "TestPassword123!";
    private const string Issuer = "test-issuer";
    private const string Audience = "test-audience";
    private const string Key = "test-only-key-for-unit-tests-12345678901234567890";
    private const int LifetimeMinutes = 15;

    private readonly Mock<IConfiguration> _configuration = new(MockBehavior.Strict);
    private readonly AuthenticationService _authenticationService;

    public AuthenticationServiceTests()
    {
        _configuration.Setup(configuration => configuration["Auth:Email"]).Returns(Email);
        _configuration.Setup(configuration => configuration["Auth:Password"]).Returns(Password);
        _configuration.Setup(configuration => configuration["JWT:Issuer"]).Returns(Issuer);
        _configuration.Setup(configuration => configuration["JWT:Audience"]).Returns(Audience);
        _configuration.Setup(configuration => configuration["JWT:Key"]).Returns(Key);
        _configuration.Setup(configuration => configuration["JWT:LifetimeMinutes"]).Returns(LifetimeMinutes.ToString());

        _authenticationService = new AuthenticationService(_configuration.Object);
    }

    [Fact]
    public void ValidateCredentials_CorrectEmailAndPassword_ReturnsTrue()
    {
        // Arrange
        // Учётные данные настроены в конструкторе.

        // Act
        var result = _authenticationService.ValidateCredentials(Email, Password);

        // Assert
        Assert.True(result);
        _configuration.Verify(configuration => configuration["Auth:Email"], Times.Once);
        _configuration.Verify(configuration => configuration["Auth:Password"], Times.Once);
    }

    [Fact]
    public void ValidateCredentials_WrongPassword_ReturnsFalse()
    {
        // Act
        var result = _authenticationService.ValidateCredentials(Email, "wrong-password");

        // Assert
        Assert.False(result);
        _configuration.Verify(configuration => configuration["Auth:Email"], Times.Once);
        _configuration.Verify(configuration => configuration["Auth:Password"], Times.Once);
    }

    [Fact]
    public void ValidateCredentials_UnknownEmail_ReturnsFalse()
    {
        // Act
        var result = _authenticationService.ValidateCredentials("unknown@example.com", Password);

        // Assert
        Assert.False(result);
        _configuration.Verify(configuration => configuration["Auth:Email"], Times.Once);
        _configuration.Verify(configuration => configuration["Auth:Password"], Times.Never);
    }

    [Theory]
    [InlineData(null, Password)]
    [InlineData("", Password)]
    [InlineData("invalid-email", Password)]
    [InlineData(Email, null)]
    [InlineData(Email, "")]
    public void ValidateCredentials_InvalidInput_ReturnsFalse(string? email, string? password)
    {
        // Act
        var result = _authenticationService.ValidateCredentials(email, password);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GenerateAccessToken_ValidCredentials_ReturnsSignedJwtAndExpiration()
    {
        // Arrange
        var before = DateTime.UtcNow;

        // Act
        var result = _authenticationService.GenerateAccessToken(Email, Password);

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
        Assert.Equal(Email, principal.FindFirst(ClaimTypes.Email)?.Value);
        Assert.Equal(Issuer, jwt.Issuer);
        Assert.Contains(Audience, jwt.Audiences);
        Assert.InRange(result.ExpiresAtUtc, before.AddMinutes(LifetimeMinutes),
            DateTime.UtcNow.AddMinutes(LifetimeMinutes));
        Assert.InRange(Math.Abs((result.ExpiresAtUtc - jwt.ValidTo).TotalSeconds), 0, 1);

        _configuration.Verify(configuration => configuration["Auth:Email"], Times.Once);
        _configuration.Verify(configuration => configuration["Auth:Password"], Times.Once);
        _configuration.Verify(configuration => configuration["JWT:Key"], Times.Once);
    }

    [Theory]
    [InlineData("unknown@example.com", Password)]
    [InlineData(Email, "wrong-password")]
    [InlineData("invalid-email", Password)]
    [InlineData(Email, "")]
    public void GenerateAccessToken_InvalidCredentials_ReturnsNull(string email, string password)
    {
        // Act
        var result = _authenticationService.GenerateAccessToken(email, password);

        // Assert
        Assert.Null(result);
        _configuration.Verify(configuration => configuration["JWT:Key"], Times.Never);
        _configuration.Verify(configuration => configuration["JWT:Issuer"], Times.Never);
    }

    [Fact]
    public void GenerateAccessToken_WrongSignatureKey_FailsValidation()
    {
        // Arrange
        var result = _authenticationService.GenerateAccessToken(Email, Password);
        Assert.NotNull(result);
        var wrongKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("another-test-only-signature-key-123456789012345"));

        // Act / Assert
        Assert.ThrowsAny<SecurityTokenException>(() =>
            new JwtSecurityTokenHandler().ValidateToken(result.Token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = Issuer,
                ValidateAudience = true,
                ValidAudience = Audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = wrongKey,
                ClockSkew = TimeSpan.Zero
            }, out _));
    }

    [Fact]
    public void GenerateMvcAuthenticationPrincipal_ValidCredentials_ReturnsAuthenticatedEmailClaim()
    {
        // Act
        var principal = _authenticationService.GenerateMvcAuthenticationPrincipal(Email, Password);

        // Assert
        Assert.NotNull(principal);
        Assert.True(principal.Identity!.IsAuthenticated);
        Assert.Equal(CookieAuthenticationDefaults.AuthenticationScheme, principal.Identity.AuthenticationType);
        Assert.Equal(Email, principal.FindFirst(ClaimTypes.Email)?.Value);
        _configuration.Verify(configuration => configuration["Auth:Email"], Times.Once);
        _configuration.Verify(configuration => configuration["Auth:Password"], Times.Once);
    }

    [Theory]
    [InlineData("unknown@example.com", Password)]
    [InlineData(Email, "wrong-password")]
    public void GenerateMvcAuthenticationPrincipal_InvalidCredentials_ReturnsNull(string email, string password)
    {
        // Act
        var principal = _authenticationService.GenerateMvcAuthenticationPrincipal(email, password);

        // Assert
        Assert.Null(principal);
    }
}
