using System.ComponentModel.DataAnnotations;

namespace Lab5_OnlineStoreApi.DTOs;

public record CategoryDto(int Id, string Name, string? Description, int ProductsCount);

public record CreateCategoryRequest(
    [property: Required(ErrorMessage = "Название категории обязательно")]
    [property: MinLength(2, ErrorMessage = "Минимум 2 символа")]
    [property: MaxLength(100)]
    string Name,

    [property: MaxLength(300)]
    string? Description
);

public record UpdateCategoryRequest(
    [property: Required(ErrorMessage = "Название категории обязательно")]
    [property: MinLength(2)]
    [property: MaxLength(100)]
    string Name,

    [property: MaxLength(300)]
    string? Description
);

public record ProductDto(
    int Id,
    string Title,
    decimal Price,
    int StockQuantity,
    int CategoryId,
    string CategoryName
);

public record CreateProductRequest(
    [property: Required(ErrorMessage = "Название товара обязательно")]
    [property: MinLength(2)]
    [property: MaxLength(150)]
    string Title,

    [property: Range(0.01, 1000000, ErrorMessage = "Цена должна быть больше 0")]
    decimal Price,

    [property: Range(0, 100000, ErrorMessage = "Остаток не может быть отрицательным")]
    int StockQuantity,

    [property: Range(1, int.MaxValue, ErrorMessage = "Укажите корректный CategoryId")]
    int CategoryId
);

public record UpdateProductRequest(
    [property: Required(ErrorMessage = "Название товара обязательно")]
    [property: MinLength(2)]
    [property: MaxLength(150)]
    string Title,

    [property: Range(0.01, 1000000, ErrorMessage = "Цена должна быть больше 0")]
    decimal Price,

    [property: Range(0, 100000, ErrorMessage = "Остаток не может быть отрицательным")]
    int StockQuantity,

    [property: Range(1, int.MaxValue)]
    int CategoryId
);

// Параметры фильтрации, сортировки и пагинации (Page и PageSize необязательны в query string)
public class ProductQueryParameters
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; } = "title";
    public string? SortDir { get; set; } = "asc";
    public int? Page { get; set; } = 1;
    public int? PageSize { get; set; } = 10;
}

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
