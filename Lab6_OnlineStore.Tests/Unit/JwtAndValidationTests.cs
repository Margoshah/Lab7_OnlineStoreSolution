using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Lab5_OnlineStoreApi.DTOs;
using Lab5_OnlineStoreApi.Models;
using Lab5_OnlineStoreApi.Options;
using Lab5_OnlineStoreApi.Services;
using Xunit;

namespace Lab6_OnlineStore.Tests.Unit;

public class JwtAndValidationTests
{
    [Fact]
    public void JwtTokenService_GenerateToken_EmbedsExpectedClaims()
    {
        var opts = Microsoft.Extensions.Options.Options.Create(new JwtOptions
        {
            Issuer = "OnlineStoreApi",
            Audience = "OnlineStoreClients",
            ExpirationMinutes = 60,
            SecretKey = "UnitTestSecretKey_WithAtLeast32Characters_2026!"
        });
        var jwtService = new JwtTokenService(opts);
        var user = new Customer { Id = 7, FullName = "Админ", Email = "admin@store.by", Role = "Admin" };

        var (token, expiresAt) = jwtService.GenerateToken(user);

        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.True(expiresAt > DateTime.UtcNow);

        var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal("Admin", parsed.Claims.First(c => c.Type == ClaimTypes.Role).Value);
        Assert.Equal("admin@store.by", parsed.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value);
    }

    [Theory]
    [InlineData("", 100, 5, 1)]
    [InlineData("Товар", 0, 5, 1)]
    [InlineData("Товар", 100, -1, 1)]
    [InlineData("Товар", 100, 5, 0)]
    public void ValidationHelper_InvalidCreateProductRequest_ReturnsErrors(
        string title, decimal price, int stock, int categoryId)
    {
        var req = new CreateProductRequest(title, price, stock, categoryId);
        var errors = ValidationHelper.Validate(req);

        Assert.NotEmpty(errors);
    }
}
