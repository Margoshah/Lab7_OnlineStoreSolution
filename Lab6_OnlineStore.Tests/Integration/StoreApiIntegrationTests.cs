using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Lab5_OnlineStoreApi.DTOs;
using Xunit;

namespace Lab6_OnlineStore.Tests.Integration;

public class StoreApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public StoreApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetProducts_Anonymous_Returns200WithSeededItems()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products?page=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var paged = await response.Content.ReadFromJsonAsync<PagedResult<ProductDto>>();
        Assert.NotNull(paged);
        Assert.True(paged!.TotalCount >= 5);
        Assert.NotEmpty(paged.Items);
    }

    [Fact]
    public async Task PostCategory_AsClientRole_Returns403Forbidden()
    {
        using var client = _factory.CreateClient();
        var auth = await LoginAsync(client, "client@store.by", "Client123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var response = await client.PostAsJsonAsync(
            "/api/categories",
            new CreateCategoryRequest("Запрещённая категория", "Тест прав доступа"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CategoryCrud_AsAdminRole_CreatesUpdatesAndDeletesSuccessfully()
    {
        using var client = _factory.CreateClient();
        var auth = await LoginAsync(client, "admin@store.by", "Admin123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        // Create
        var createResp = await client.PostAsJsonAsync(
            "/api/categories",
            new CreateCategoryRequest("Интеграционные мониторы", "Тест CRUD"));
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<CategoryDto>();
        Assert.NotNull(created);

        // Update
        var updateResp = await client.PutAsJsonAsync(
            $"/api/categories/{created!.Id}",
            new UpdateCategoryRequest("Обновлённые мониторы", "Обновлено"));
        Assert.Equal(HttpStatusCode.OK, updateResp.StatusCode);
        var updated = await updateResp.Content.ReadFromJsonAsync<CategoryDto>();
        Assert.Equal("Обновлённые мониторы", updated!.Name);

        // Delete
        var deleteResp = await client.DeleteAsync($"/api/categories/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_AsClient_Returns201AndDeductsStock()
    {
        using var client = _factory.CreateClient();
        var auth = await LoginAsync(client, "client@store.by", "Client123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var beforeProduct = await client.GetFromJsonAsync<ProductDto>("/api/products/3");
        Assert.NotNull(beforeProduct);

        var orderResp = await client.PostAsJsonAsync(
            "/api/orders",
            new CreateOrderRequest(new List<OrderItemInput> { new(3, 2) }));

        Assert.Equal(HttpStatusCode.Created, orderResp.StatusCode);
        var order = await orderResp.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(order);
        Assert.Equal(beforeProduct!.Price * 2, order!.TotalAmount);

        var afterProduct = await client.GetFromJsonAsync<ProductDto>("/api/products/3");
        Assert.Equal(beforeProduct.StockQuantity - 2, afterProduct!.StockQuantity);
    }

    private static async Task<AuthResponse> LoginAsync(HttpClient client, string email, string password)
    {
        var resp = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<AuthResponse>())!;
    }
}
