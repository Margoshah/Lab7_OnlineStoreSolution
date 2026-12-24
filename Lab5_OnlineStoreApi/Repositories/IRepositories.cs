using Lab5_OnlineStoreApi.DTOs;
using Lab5_OnlineStoreApi.Models;

namespace Lab5_OnlineStoreApi.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<bool> HasProductsAsync(int categoryId);
    Task<Category> AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}

public interface IProductRepository
{
    Task<(List<Product> Items, int TotalCount)> GetPagedAsync(ProductQueryParameters query, int page, int pageSize);
    Task<Product?> GetByIdAsync(int id);
    Task<bool> IsInAnyOrderAsync(int productId);
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
}

public interface IOrderRepository
{
    Task<List<Order>> GetAllWithDetailsAsync(int? customerIdFilter = null);
    Task<Order?> GetByIdWithDetailsAsync(int id);
    Task<Order> CreateOrderWithStockDeductionAsync(int customerId, List<(Product Product, int Quantity)> lines);
    Task UpdateStatusAsync(Order order, string newStatus);
}
