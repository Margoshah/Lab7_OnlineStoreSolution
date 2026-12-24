using Lab5_OnlineStoreApi.DTOs;
using Lab5_OnlineStoreApi.Models;
using Lab5_OnlineStoreApi.Options;
using Lab5_OnlineStoreApi.Repositories;
using Lab5_OnlineStoreApi.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace Lab6_OnlineStore.Tests.Unit;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepoMock = new();
    private readonly Mock<ICategoryRepository> _categoryRepoMock = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        var settings = Microsoft.Extensions.Options.Options.Create(new StoreSettingsOptions
        {
            StoreName = "TestStore",
            DefaultPageSize = 10,
            MaxPageSize = 50
        });
        _service = new ProductService(
            _productRepoMock.Object,
            _categoryRepoMock.Object,
            settings,
            NullLogger<ProductService>.Instance);
    }

    [Fact]
    public async Task CreateAsync_WhenCategoryDoesNotExist_ThrowsKeyNotFoundException()
    {
        _categoryRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Category?)null);
        var request = new CreateProductRequest("Тестовый монитор", 500m, 5, 999);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.CreateAsync(request));
        _productRepoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenCategoryExists_ReturnsMappedProductDto()
    {
        var category = new Category { Id = 1, Name = "Электроника" };
        _categoryRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);
        _productRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product p) =>
            {
                p.Id = 42;
                p.Category = category;
                return p;
            });

        var result = await _service.CreateAsync(new CreateProductRequest("  Планшет Pro  ", 899.99m, 12, 1));

        Assert.Equal(42, result.Id);
        Assert.Equal("Планшет Pro", result.Title);
        Assert.Equal(899.99m, result.Price);
        Assert.Equal("Электроника", result.CategoryName);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductUsedInOrders_ThrowsInvalidOperationException()
    {
        var product = new Product { Id = 7, Title = "Ноутбук", Price = 2000m, StockQuantity = 5 };
        _productRepoMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(product);
        _productRepoMock.Setup(r => r.IsInAnyOrderAsync(7)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteAsync(7));
        _productRepoMock.Verify(r => r.DeleteAsync(It.IsAny<Product>()), Times.Never);
    }

    [Theory]
    [InlineData(0, 0, 1, 10, 25, 3)]
    [InlineData(-2, 500, 1, 50, 120, 3)]
    [InlineData(2, 5, 2, 5, 12, 3)]
    public async Task GetPagedAsync_ClampsPageAndPageSizeAndCalculatesTotalPages(
        int inputPage, int inputSize, int expectedPage, int expectedSize, int totalCount, int expectedTotalPages)
    {
        _productRepoMock
            .Setup(r => r.GetPagedAsync(It.IsAny<ProductQueryParameters>(), expectedPage, expectedSize))
            .ReturnsAsync((new List<Product>(), totalCount));

        var query = new ProductQueryParameters { Page = inputPage, PageSize = inputSize };
        var result = await _service.GetPagedAsync(query);

        Assert.Equal(expectedPage, result.Page);
        Assert.Equal(expectedSize, result.PageSize);
        Assert.Equal(expectedTotalPages, result.TotalPages);
        _productRepoMock.Verify(r => r.GetPagedAsync(query, expectedPage, expectedSize), Times.Once);
    }
}
