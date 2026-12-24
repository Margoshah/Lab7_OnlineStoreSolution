using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Lab6_OnlineStoreBlazor.Models;

namespace Lab6_OnlineStoreBlazor.Services;

/// <summary>
/// Клиент взаимодействия с REST API из ЛР №5 через IHttpClientFactory и JWT Bearer.
/// </summary>
public class StoreApiClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly AuthStateService _authState;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public StoreApiClient(IHttpClientFactory httpClientFactory, AuthStateService authState)
    {
        _httpClientFactory = httpClientFactory;
        _authState = authState;
    }

    private HttpClient CreateClient()
    {
        var client = _httpClientFactory.CreateClient("StoreApi");
        if (_authState.IsAuthenticated)
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authState.CurrentUser!.Token);
        }
        return client;
    }

    // === Аутентификация ===
    public async Task<ApiResult<AuthResponseModel>> LoginAsync(LoginModel model)
    {
        using var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", model);
        return await ParseResponseAsync<AuthResponseModel>(response);
    }

    public async Task<ApiResult<AuthResponseModel>> RegisterAsync(RegisterModel model)
    {
        using var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", model);
        return await ParseResponseAsync<AuthResponseModel>(response);
    }

    // === Категории (CRUD) ===
    public async Task<ApiResult<List<CategoryModel>>> GetCategoriesAsync()
    {
        using var client = CreateClient();
        var response = await client.GetAsync("/api/categories");
        return await ParseResponseAsync<List<CategoryModel>>(response);
    }

    public async Task<ApiResult<CategoryModel>> CreateCategoryAsync(CategoryFormModel model)
    {
        using var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/categories", model);
        return await ParseResponseAsync<CategoryModel>(response);
    }

    public async Task<ApiResult<CategoryModel>> UpdateCategoryAsync(int id, CategoryFormModel model)
    {
        using var client = CreateClient();
        var response = await client.PutAsJsonAsync($"/api/categories/{id}", model);
        return await ParseResponseAsync<CategoryModel>(response);
    }

    public async Task<ApiResult<bool>> DeleteCategoryAsync(int id)
    {
        using var client = CreateClient();
        var response = await client.DeleteAsync($"/api/categories/{id}");
        return await ParseEmptyResponseAsync(response);
    }

    // === Товары (CRUD + фильтрация/сортировка/пагинация) ===
    public async Task<ApiResult<PagedResultModel<ProductModel>>> GetProductsAsync(
        string? search = null,
        int? categoryId = null,
        string sortBy = "title",
        string sortDir = "asc",
        int page = 1,
        int pageSize = 10)
    {
        using var client = CreateClient();
        var queryParts = new List<string>
        {
            $"sortBy={Uri.EscapeDataString(sortBy)}",
            $"sortDir={Uri.EscapeDataString(sortDir)}",
            $"page={page}",
            $"pageSize={pageSize}"
        };
        if (!string.IsNullOrWhiteSpace(search))
            queryParts.Add($"search={Uri.EscapeDataString(search)}");
        if (categoryId.HasValue && categoryId.Value > 0)
            queryParts.Add($"categoryId={categoryId.Value}");

        var url = "/api/products?" + string.Join("&", queryParts);
        var response = await client.GetAsync(url);
        return await ParseResponseAsync<PagedResultModel<ProductModel>>(response);
    }

    public async Task<ApiResult<ProductModel>> CreateProductAsync(ProductFormModel model)
    {
        using var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/products", model);
        return await ParseResponseAsync<ProductModel>(response);
    }

    public async Task<ApiResult<ProductModel>> UpdateProductAsync(int id, ProductFormModel model)
    {
        using var client = CreateClient();
        var response = await client.PutAsJsonAsync($"/api/products/{id}", model);
        return await ParseResponseAsync<ProductModel>(response);
    }

    public async Task<ApiResult<bool>> DeleteProductAsync(int id)
    {
        using var client = CreateClient();
        var response = await client.DeleteAsync($"/api/products/{id}");
        return await ParseEmptyResponseAsync(response);
    }

    // === Заказы ===
    public async Task<ApiResult<List<OrderModel>>> GetOrdersAsync()
    {
        using var client = CreateClient();
        var response = await client.GetAsync("/api/orders");
        return await ParseResponseAsync<List<OrderModel>>(response);
    }

    public async Task<ApiResult<OrderModel>> CreateOrderAsync(CreateOrderPayload payload)
    {
        using var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/orders", payload);
        return await ParseResponseAsync<OrderModel>(response);
    }

    public async Task<ApiResult<OrderModel>> UpdateOrderStatusAsync(int orderId, string status)
    {
        using var client = CreateClient();
        var response = await client.PutAsJsonAsync($"/api/orders/{orderId}/status", new { status });
        return await ParseResponseAsync<OrderModel>(response);
    }

    // === Разбор ответов и ProblemDetails ===
    private static async Task<ApiResult<T>> ParseResponseAsync<T>(HttpResponseMessage response)
    {
        var status = (int)response.StatusCode;
        if (response.IsSuccessStatusCode)
        {
            var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
            return new ApiResult<T> { Success = true, Data = data, StatusCode = status };
        }

        var error = await ExtractErrorMessageAsync(response);
        return new ApiResult<T> { Success = false, ErrorMessage = error, StatusCode = status };
    }

    private static async Task<ApiResult<bool>> ParseEmptyResponseAsync(HttpResponseMessage response)
    {
        var status = (int)response.StatusCode;
        if (response.IsSuccessStatusCode)
            return new ApiResult<bool> { Success = true, Data = true, StatusCode = status };

        var error = await ExtractErrorMessageAsync(response);
        return new ApiResult<bool> { Success = false, ErrorMessage = error, StatusCode = status };
    }

    private static async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response)
    {
        var status = (int)response.StatusCode;
        var raw = await response.Content.ReadAsStringAsync();

        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                var root = doc.RootElement;

                if (root.TryGetProperty("errors", out var errorsEl) && errorsEl.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();
                    foreach (var prop in errorsEl.EnumerateObject())
                    {
                        foreach (var item in prop.Value.EnumerateArray())
                            messages.Add(item.GetString() ?? prop.Name);
                    }
                    if (messages.Count > 0)
                        return string.Join("; ", messages);
                }

                if (root.TryGetProperty("detail", out var detailEl) && !string.IsNullOrWhiteSpace(detailEl.GetString()))
                    return detailEl.GetString()!;

                if (root.TryGetProperty("title", out var titleEl) && !string.IsNullOrWhiteSpace(titleEl.GetString()))
                    return titleEl.GetString()!;
            }
            catch
            {
                // Не JSON — возвращаем статус
            }
        }

        return status switch
        {
            401 => "Требуется авторизация (401 Unauthorized). Войдите в систему.",
            403 => "Недостаточно прав для этой операции (403 Forbidden).",
            404 => "Запрашиваемый ресурс не найден (404 Not Found).",
            _ => $"Ошибка API (HTTP {status})."
        };
    }
}
