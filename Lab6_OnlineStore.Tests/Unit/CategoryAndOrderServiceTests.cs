using Lab5_OnlineStoreApi.DTOs;
using Lab5_OnlineStoreApi.Models;
using Lab5_OnlineStoreApi.Repositories;
using Lab5_OnlineStoreApi.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Lab6_OnlineStore.Tests.Unit;

public class CategoryAndOrderServiceTests
{
    [Fact]
    public async Task CategoryService_DeleteAsync_WhenHasProducts_ThrowsInvalidOperationException()
    {
        var repoMock = new Mock<ICategoryRepository>();
        repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Category { Id = 1, Name = "Электроника" });
        repoMock.Setup(r => r.HasProductsAsync(1)).ReturnsAsync(true);

        var service = new CategoryService(repoMock.Object, NullLogger<CategoryService>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(1));
        repoMock.Verify(r => r.DeleteAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task OrderService_GetOrderByIdAsync_WhenClientRequestsForeignOrder_ThrowsUnauthorizedAccessException()
    {
        var orderRepoMock = new Mock<IOrderRepository>();
        var productRepoMock = new Mock<IProductRepository>();
        orderRepoMock.Setup(r => r.GetByIdWithDetailsAsync(10)).ReturnsAsync(new Order
        {
            Id = 10,
            CustomerId = 99,
            Status = "Paid",
            Customer = new Customer { Id = 99, FullName = "Чужой Клиент" }
        });

        var service = new OrderService(orderRepoMock.Object, productRepoMock.Object, NullLogger<OrderService>.Instance);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.GetOrderByIdAsync(orderId: 10, currentUserId: 2, isAdmin: false));
    }

    [Fact]
    public async Task OrderService_CreateOrderAsync_GroupsDuplicateProductsAndCalculatesTotal()
    {
        var orderRepoMock = new Mock<IOrderRepository>();
        var productRepoMock = new Mock<IProductRepository>();
        var mouse = new Product { Id = 3, Title = "Мышь", Price = 50m, StockQuantity = 20 };

        productRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(mouse);
        orderRepoMock
            .Setup(r => r.CreateOrderWithStockDeductionAsync(2, It.IsAny<List<(Product Product, int Quantity)>>()))
            .ReturnsAsync((int customerId, List<(Product Product, int Quantity)> lines) => new Order
            {
                Id = 5,
                CustomerId = customerId,
                Status = "New",
                Customer = new Customer { Id = customerId, FullName = "Иванов И.И." },
                OrderItems = lines.Select(l => new OrderItem
                {
                    ProductId = l.Product.Id,
                    Product = l.Product,
                    Quantity = l.Quantity,
                    UnitPrice = l.Product.Price
                }).ToList()
            });

        var service = new OrderService(orderRepoMock.Object, productRepoMock.Object, NullLogger<OrderService>.Instance);
        var req = new CreateOrderRequest(new List<OrderItemInput>
        {
            new(ProductId: 3, Quantity: 2),
            new(ProductId: 3, Quantity: 3)
        });

        var result = await service.CreateOrderAsync(customerId: 2, req);

        Assert.Equal(5, result.Id);
        Assert.Single(result.Items);
        Assert.Equal(5, result.Items[0].Quantity);
        Assert.Equal(250m, result.TotalAmount);
    }
}
