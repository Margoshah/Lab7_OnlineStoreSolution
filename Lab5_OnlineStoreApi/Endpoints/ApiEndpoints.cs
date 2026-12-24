using System.Security.Claims;
using Lab5_OnlineStoreApi.DTOs;
using Lab5_OnlineStoreApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Lab5_OnlineStoreApi.Endpoints;

public static class ApiEndpoints
{
    public static void MapStoreEndpoints(this WebApplication app)
    {
        var authGroup = app.MapGroup("/api/auth")
            .WithTags("1. Аутентификация (JWT)");

        authGroup.MapPost("/register", async Task<Results<Created<AuthResponse>, ValidationProblem>> (
            [FromBody] RegisterRequest req,
            AuthService authService) =>
        {
            var errors = ValidationHelper.Validate(req);
            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            var response = await authService.RegisterAsync(req);
            return TypedResults.Created($"/api/users/{response.UserId}", response);
        })
        .WithSummary("Регистрация нового клиента (выдаёт JWT с ролью Client)");

        authGroup.MapPost("/login", async Task<Results<Ok<AuthResponse>, ValidationProblem>> (
            [FromBody] LoginRequest req,
            AuthService authService) =>
        {
            var errors = ValidationHelper.Validate(req);
            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            var response = await authService.LoginAsync(req);
            return TypedResults.Ok(response);
        })
        .WithSummary("Вход в систему по Email и паролю (выдаёт JWT-токен)");

        var categoriesGroup = app.MapGroup("/api/categories")
            .WithTags("2. Категории товаров");

        categoriesGroup.MapGet("/", async (CategoryService service) =>
            TypedResults.Ok(await service.GetAllAsync()))
            .AllowAnonymous()
            .WithSummary("Получить список всех категорий");

        categoriesGroup.MapGet("/{id:int}", async (int id, CategoryService service) =>
            TypedResults.Ok(await service.GetByIdAsync(id)))
            .AllowAnonymous()
            .WithSummary("Получить категорию по ID");

        categoriesGroup.MapPost("/", async Task<Results<Created<CategoryDto>, ValidationProblem>> (
            [FromBody] CreateCategoryRequest req,
            CategoryService service) =>
        {
            var errors = ValidationHelper.Validate(req);
            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            var created = await service.CreateAsync(req);
            return TypedResults.Created($"/api/categories/{created.Id}", created);
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Создать категорию [Только Admin]");

        categoriesGroup.MapPut("/{id:int}", async Task<Results<Ok<CategoryDto>, ValidationProblem>> (
            int id,
            [FromBody] UpdateCategoryRequest req,
            CategoryService service) =>
        {
            var errors = ValidationHelper.Validate(req);
            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            return TypedResults.Ok(await service.UpdateAsync(id, req));
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Обновить категорию [Только Admin]");

        categoriesGroup.MapDelete("/{id:int}", async (int id, CategoryService service) =>
        {
            await service.DeleteAsync(id);
            return TypedResults.NoContent();
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Удалить категорию [Только Admin]");

        var productsGroup = app.MapGroup("/api/products")
            .WithTags("3. Товары каталога");

        productsGroup.MapGet("/", async (
            [AsParameters] ProductQueryParameters query,
            ProductService service) =>
            TypedResults.Ok(await service.GetPagedAsync(query)))
            .AllowAnonymous()
            .WithSummary("Получить товары с фильтрацией, сортировкой и пагинацией");

        productsGroup.MapGet("/{id:int}", async (int id, ProductService service) =>
            TypedResults.Ok(await service.GetByIdAsync(id)))
            .AllowAnonymous()
            .WithSummary("Получить товар по ID");

        productsGroup.MapPost("/", async Task<Results<Created<ProductDto>, ValidationProblem>> (
            [FromBody] CreateProductRequest req,
            ProductService service) =>
        {
            var errors = ValidationHelper.Validate(req);
            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            var created = await service.CreateAsync(req);
            return TypedResults.Created($"/api/products/{created.Id}", created);
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Добавить новый товар [Только Admin]");

        productsGroup.MapPut("/{id:int}", async Task<Results<Ok<ProductDto>, ValidationProblem>> (
            int id,
            [FromBody] UpdateProductRequest req,
            ProductService service) =>
        {
            var errors = ValidationHelper.Validate(req);
            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            return TypedResults.Ok(await service.UpdateAsync(id, req));
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Обновить товар [Только Admin]");

        productsGroup.MapDelete("/{id:int}", async (int id, ProductService service) =>
        {
            await service.DeleteAsync(id);
            return TypedResults.NoContent();
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Удалить товар [Только Admin]");

        var ordersGroup = app.MapGroup("/api/orders")
            .WithTags("4. Заказы")
            .RequireAuthorization();

        ordersGroup.MapGet("/", async (ClaimsPrincipal user, OrderService service) =>
        {
            var (userId, isAdmin) = GetUserContext(user);
            return TypedResults.Ok(await service.GetOrdersAsync(userId, isAdmin));
        })
        .WithSummary("Получить заказы (Admin видит все, Client — только свои)");

        ordersGroup.MapGet("/{id:int}", async (int id, ClaimsPrincipal user, OrderService service) =>
        {
            var (userId, isAdmin) = GetUserContext(user);
            return TypedResults.Ok(await service.GetOrderByIdAsync(id, userId, isAdmin));
        })
        .WithSummary("Получить детали заказа по ID");

        ordersGroup.MapPost("/", async Task<Results<Created<OrderDto>, ValidationProblem>> (
            [FromBody] CreateOrderRequest req,
            ClaimsPrincipal user,
            OrderService service) =>
        {
            var errors = ValidationHelper.Validate(req);
            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            var (userId, _) = GetUserContext(user);
            var created = await service.CreateOrderAsync(userId, req);
            return TypedResults.Created($"/api/orders/{created.Id}", created);
        })
        .WithSummary("Оформить новый заказ (со списанием остатков в транзакции)");

        ordersGroup.MapPut("/{id:int}/status", async Task<Results<Ok<OrderDto>, ValidationProblem>> (
            int id,
            [FromBody] UpdateOrderStatusRequest req,
            OrderService service) =>
        {
            var errors = ValidationHelper.Validate(req);
            if (errors.Count > 0)
                return TypedResults.ValidationProblem(errors);

            return TypedResults.Ok(await service.UpdateStatusAsync(id, req));
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Изменить статус заказа [Только Admin]");
    }

    private static (int UserId, bool IsAdmin) GetUserContext(ClaimsPrincipal user)
    {
        var idClaim = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Не удалось определить пользователя из токена.");
        int userId = int.Parse(idClaim);
        bool isAdmin = user.IsInRole("Admin");
        return (userId, isAdmin);
    }
}
