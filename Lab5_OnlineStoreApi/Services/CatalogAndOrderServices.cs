using Lab5_OnlineStoreApi.DTOs;
using Lab5_OnlineStoreApi.Models;
using Lab5_OnlineStoreApi.Options;
using Lab5_OnlineStoreApi.Repositories;
using Microsoft.Extensions.Options;

namespace Lab5_OnlineStoreApi.Services;

public class CategoryService
{
    private readonly ICategoryRepository _repo;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ICategoryRepository repo, ILogger<CategoryService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(c => new CategoryDto(c.Id, c.Name, c.Description, c.Products.Count)).ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(int id)
    {
        var c = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Категория с ID={id} не найдена.");
        return new CategoryDto(c.Id, c.Name, c.Description, c.Products.Count);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest req)
    {
        var created = await _repo.AddAsync(new Category
        {
            Name = req.Name.Trim(),
            Description = req.Description?.Trim()
        });
        _logger.LogInformation("Создана категория Id={Id}: {Name}", created.Id, created.Name);
        return new CategoryDto(created.Id, created.Name, created.Description, 0);
    }

    public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryRequest req)
    {
        var category = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Категория с ID={id} не найдена.");

        category.Name = req.Name.Trim();
        category.Description = req.Description?.Trim();
        await _repo.UpdateAsync(category);

        _logger.LogInformation("Обновлена категория Id={Id}", id);
        return new CategoryDto(category.Id, category.Name, category.Description, category.Products.Count);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Категория с ID={id} не найдена.");

        if (await _repo.HasProductsAsync(id))
            throw new InvalidOperationException("Нельзя удалить категорию, в которой есть товары (Restrict).");

        await _repo.DeleteAsync(category);
        _logger.LogInformation("Удалена категория Id={Id}", id);
    }
}

public class ProductService
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;
    private readonly StoreSettingsOptions _settings;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IProductRepository productRepo,
        ICategoryRepository categoryRepo,
        IOptions<StoreSettingsOptions> settings,
        ILogger<ProductService> logger)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(ProductQueryParameters query)
    {
        int rawPage = query.Page ?? 1;
        int rawPageSize = query.PageSize ?? _settings.DefaultPageSize;
        int page = rawPage < 1 ? 1 : rawPage;
        int pageSize = rawPageSize < 1 ? _settings.DefaultPageSize : Math.Min(rawPageSize, _settings.MaxPageSize);

        var (items, totalCount) = await _productRepo.GetPagedAsync(query, page, pageSize);
        var dtos = items.Select(MapToDto).ToList();
        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<ProductDto>(dtos, totalCount, page, pageSize, totalPages);
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var p = await _productRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Товар с ID={id} не найден.");
        return MapToDto(p);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest req)
    {
        _ = await _categoryRepo.GetByIdAsync(req.CategoryId)
            ?? throw new KeyNotFoundException($"Категория с ID={req.CategoryId} не найдена.");

        var created = await _productRepo.AddAsync(new Product
        {
            Title = req.Title.Trim(),
            Price = req.Price,
            StockQuantity = req.StockQuantity,
            CategoryId = req.CategoryId
        });

        _logger.LogInformation("Добавлен товар Id={Id}: {Title} ({Price} BYN)", created.Id, created.Title, created.Price);
        return MapToDto(created);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest req)
    {
        var product = await _productRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Товар с ID={id} не найден.");

        _ = await _categoryRepo.GetByIdAsync(req.CategoryId)
            ?? throw new KeyNotFoundException($"Категория с ID={req.CategoryId} не найдена.");

        product.Title = req.Title.Trim();
        product.Price = req.Price;
        product.StockQuantity = req.StockQuantity;
        product.CategoryId = req.CategoryId;

        await _productRepo.UpdateAsync(product);
        _logger.LogInformation("Обновлён товар Id={Id}", id);
        return MapToDto(product);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _productRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Товар с ID={id} не найден.");

        if (await _productRepo.IsInAnyOrderAsync(id))
            throw new InvalidOperationException("Нельзя удалить товар, который уже входит в оформленные заказы.");

        await _productRepo.DeleteAsync(product);
        _logger.LogInformation("Удалён товар Id={Id}", id);
    }

    private static ProductDto MapToDto(Product p) =>
        new(p.Id, p.Title, p.Price, p.StockQuantity, p.CategoryId, p.Category?.Name ?? string.Empty);
}

public class OrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IOrderRepository orderRepo, IProductRepository productRepo, ILogger<OrderService> logger)
    {
        _orderRepo = orderRepo;
        _productRepo = productRepo;
        _logger = logger;
    }

    public async Task<List<OrderDto>> GetOrdersAsync(int currentUserId, bool isAdmin)
    {
        int? filter = isAdmin ? null : currentUserId;
        var orders = await _orderRepo.GetAllWithDetailsAsync(filter);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderDto> GetOrderByIdAsync(int orderId, int currentUserId, bool isAdmin)
    {
        var order = await _orderRepo.GetByIdWithDetailsAsync(orderId)
            ?? throw new KeyNotFoundException($"Заказ с ID={orderId} не найден.");

        if (!isAdmin && order.CustomerId != currentUserId)
            throw new UnauthorizedAccessException("Вы можете просматривать только собственные заказы.");

        return MapToDto(order);
    }

    public async Task<OrderDto> CreateOrderAsync(int customerId, CreateOrderRequest req)
    {
        var groupedItems = req.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var lines = new List<(Product Product, int Quantity)>();
        foreach (var item in groupedItems)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId)
                ?? throw new KeyNotFoundException($"Товар с ID={item.ProductId} не найден.");
            lines.Add((product, item.Quantity));
        }

        var order = await _orderRepo.CreateOrderWithStockDeductionAsync(customerId, lines);
        _logger.LogInformation("Клиент Id={CustomerId} оформил заказ #{OrderId}", customerId, order.Id);
        return MapToDto(order);
    }

    public async Task<OrderDto> UpdateStatusAsync(int orderId, UpdateOrderStatusRequest req)
    {
        var order = await _orderRepo.GetByIdWithDetailsAsync(orderId)
            ?? throw new KeyNotFoundException($"Заказ с ID={orderId} не найден.");

        await _orderRepo.UpdateStatusAsync(order, req.Status);
        _logger.LogInformation("Статус заказа #{OrderId} изменён на {Status}", orderId, req.Status);
        return MapToDto(order);
    }

    private static OrderDto MapToDto(Order o)
    {
        var items = o.OrderItems.Select(oi => new OrderItemDto(
            oi.ProductId,
            oi.Product?.Title ?? string.Empty,
            oi.Quantity,
            oi.UnitPrice,
            oi.Quantity * oi.UnitPrice
        )).ToList();

        return new OrderDto(
            o.Id,
            o.OrderDate,
            o.Status,
            o.CustomerId,
            o.Customer?.FullName ?? string.Empty,
            items.Sum(i => i.Subtotal),
            items
        );
    }
}
