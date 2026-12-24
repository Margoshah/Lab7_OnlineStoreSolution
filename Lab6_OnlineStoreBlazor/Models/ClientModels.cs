using System.ComponentModel.DataAnnotations;

namespace Lab6_OnlineStoreBlazor.Models;

// === Авторизация ===
public class LoginModel
{
    [Required(ErrorMessage = "Введите Email")]
    [EmailAddress(ErrorMessage = "Некорректный формат Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите пароль")]
    public string Password { get; set; } = string.Empty;
}

public class RegisterModel
{
    [Required(ErrorMessage = "Введите ФИО")]
    [MinLength(3, ErrorMessage = "Минимум 3 символа")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите Email")]
    [EmailAddress(ErrorMessage = "Некорректный формат Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите пароль")]
    [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите телефон")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите адрес доставки")]
    public string ShippingAddress { get; set; } = string.Empty;
}

public class AuthResponseModel
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

// === Категории ===
public class CategoryModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int ProductsCount { get; set; }
}

public class CategoryFormModel
{
    [Required(ErrorMessage = "Название категории обязательно")]
    [MinLength(2, ErrorMessage = "Минимум 2 символа")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }
}

// === Товары ===
public class ProductModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}

public class ProductFormModel
{
    [Required(ErrorMessage = "Название товара обязательно")]
    [MinLength(2, ErrorMessage = "Минимум 2 символа")]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "Цена должна быть больше 0")]
    public decimal Price { get; set; } = 100m;

    [Range(0, 100000, ErrorMessage = "Остаток не может быть отрицательным")]
    public int StockQuantity { get; set; } = 10;

    [Range(1, int.MaxValue, ErrorMessage = "Выберите категорию")]
    public int CategoryId { get; set; }
}

public class PagedResultModel<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

// === Заказы ===
public class OrderItemModel
{
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

public class OrderModel
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public List<OrderItemModel> Items { get; set; } = new();
}

public class CreateOrderItemInput
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CreateOrderPayload
{
    public List<CreateOrderItemInput> Items { get; set; } = new();
}

// === Универсальный результат вызова API ===
public class ApiResult<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public int StatusCode { get; set; }
}
