using Lab5_OnlineStoreApi.Data;
using Lab5_OnlineStoreApi.DTOs;
using Lab5_OnlineStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab5_OnlineStoreApi.Services;

public class AuthService
{
    private readonly StoreDbContext _db;
    private readonly JwtTokenService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(StoreDbContext db, JwtTokenService jwtService, ILogger<AuthService> logger)
    {
        _db = db;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest req)
    {
        var normalizedEmail = req.Email.Trim().ToLower();
        if (await _db.Customers.AnyAsync(c => c.Email.ToLower() == normalizedEmail))
            throw new InvalidOperationException($"Пользователь с email '{req.Email}' уже зарегистрирован.");

        var customer = new Customer
        {
            FullName = req.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = DbInitializer.HashPassword(req.Password),
            Role = "Client",
            Profile = new CustomerProfile
            {
                Phone = req.Phone.Trim(),
                ShippingAddress = req.ShippingAddress.Trim(),
                LoyaltyLevel = "Standard"
            }
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Зарегистрирован новый клиент: {Email} (Id={Id})", customer.Email, customer.Id);

        var (token, expiresAt) = _jwtService.GenerateToken(customer);
        return new AuthResponse(customer.Id, customer.FullName, customer.Email, customer.Role, token, expiresAt);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest req)
    {
        var normalizedEmail = req.Email.Trim().ToLower();
        var user = await _db.Customers.FirstOrDefaultAsync(c => c.Email.ToLower() == normalizedEmail);

        if (user is null || user.PasswordHash != DbInitializer.HashPassword(req.Password))
            throw new UnauthorizedAccessException("Неверный email или пароль.");

        _logger.LogInformation("Успешный вход пользователя: {Email} (Роль: {Role})", user.Email, user.Role);

        var (token, expiresAt) = _jwtService.GenerateToken(user);
        return new AuthResponse(user.Id, user.FullName, user.Email, user.Role, token, expiresAt);
    }
}
