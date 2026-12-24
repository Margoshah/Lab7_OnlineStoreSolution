using System.ComponentModel.DataAnnotations;

namespace Lab5_OnlineStoreApi.DTOs;

public record OrderItemInput(
    [property: Range(1, int.MaxValue, ErrorMessage = "Укажите корректный ProductId")]
    int ProductId,

    [property: Range(1, 1000, ErrorMessage = "Количество должно быть от 1 до 1000")]
    int Quantity
);

public record CreateOrderRequest(
    [property: Required]
    [property: MinLength(1, ErrorMessage = "Заказ должен содержать хотя бы один товар")]
    List<OrderItemInput> Items
);

public record UpdateOrderStatusRequest(
    [property: Required]
    [property: RegularExpression("^(New|Paid|Shipped|Delivered|Cancelled)$",
        ErrorMessage = "Допустимые статусы: New, Paid, Shipped, Delivered, Cancelled")]
    string Status
);

public record OrderItemDto(
    int ProductId,
    string ProductTitle,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal
);

public record OrderDto(
    int Id,
    DateTime OrderDate,
    string Status,
    int CustomerId,
    string CustomerName,
    decimal TotalAmount,
    List<OrderItemDto> Items
);
