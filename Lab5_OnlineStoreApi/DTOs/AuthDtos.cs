using System.ComponentModel.DataAnnotations;

namespace Lab5_OnlineStoreApi.DTOs;

public record RegisterRequest(
    [property: Required(ErrorMessage = "ФИО обязательно")]
    [property: MinLength(3, ErrorMessage = "Минимум 3 символа")]
    [property: MaxLength(120)]
    string FullName,

    [property: Required(ErrorMessage = "Email обязателен")]
    [property: EmailAddress(ErrorMessage = "Некорректный формат Email")]
    string Email,

    [property: Required(ErrorMessage = "Пароль обязателен")]
    [property: MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
    string Password,

    [property: Required(ErrorMessage = "Телефон обязателен")]
    [property: MaxLength(20)]
    string Phone,

    [property: Required(ErrorMessage = "Адрес доставки обязателен")]
    [property: MaxLength(250)]
    string ShippingAddress
);

public record LoginRequest(
    [property: Required(ErrorMessage = "Email обязателен")]
    [property: EmailAddress(ErrorMessage = "Некорректный формат Email")]
    string Email,

    [property: Required(ErrorMessage = "Пароль обязателен")]
    string Password
);

public record AuthResponse(
    int UserId,
    string FullName,
    string Email,
    string Role,
    string Token,
    DateTime ExpiresAt
);
