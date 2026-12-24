using Lab5_OnlineStoreApi.Data;
using Lab5_OnlineStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab5_OnlineStoreApi.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly StoreDbContext _db;

    public OrderRepository(StoreDbContext db)
    {
        _db = db;
    }

    public Task<List<Order>> GetAllWithDetailsAsync(int? customerIdFilter = null)
    {
        IQueryable<Order> query = _db.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product);

        if (customerIdFilter.HasValue)
            query = query.Where(o => o.CustomerId == customerIdFilter.Value);

        return query.OrderByDescending(o => o.OrderDate).ToListAsync();
    }

    public Task<Order?> GetByIdWithDetailsAsync(int id) =>
        _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Order> CreateOrderWithStockDeductionAsync(int customerId, List<(Product Product, int Quantity)> lines)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var order = new Order
            {
                CustomerId = customerId,
                Status = "New",
                OrderDate = DateTime.UtcNow
            };

            foreach (var (product, qty) in lines)
            {
                if (product.StockQuantity < qty)
                    throw new InvalidOperationException(
                        $"Недостаточно товара «{product.Title}» на складе (доступно {product.StockQuantity} шт., запрошено {qty} шт.).");

                product.StockQuantity -= qty;
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = qty,
                    UnitPrice = product.Price
                });
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return (await GetByIdWithDetailsAsync(order.Id))!;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateStatusAsync(Order order, string newStatus)
    {
        order.Status = newStatus;
        await _db.SaveChangesAsync();
    }
}
