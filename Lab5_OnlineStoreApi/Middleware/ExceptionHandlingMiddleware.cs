using Microsoft.AspNetCore.Mvc;

namespace Lab5_OnlineStoreApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var startedAt = DateTime.UtcNow;
        try
        {
            await _next(context);
            var elapsedMs = (DateTime.UtcNow - startedAt).TotalMilliseconds;
            _logger.LogInformation("HTTP {Method} {Path} -> {StatusCode} ({Elapsed:F1} ms)",
                context.Request.Method, context.Request.Path, context.Response.StatusCode, elapsedMs);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Ресурс не найден: {Message}", ex.Message);
            await WriteProblemDetailsAsync(context, StatusCodes.Status404NotFound, "Ресурс не найден", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Нарушение бизнес-правила: {Message}", ex.Message);
            await WriteProblemDetailsAsync(context, StatusCodes.Status400BadRequest, "Ошибка бизнес-логики", ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Отказано в доступе: {Message}", ex.Message);
            await WriteProblemDetailsAsync(context, StatusCodes.Status403Forbidden, "Доступ запрещён", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Непредвиденная ошибка сервера при обработке {Path}", context.Request.Path);
            await WriteProblemDetailsAsync(context, StatusCodes.Status500InternalServerError,
                "Внутренняя ошибка сервера", "Произошла непредвиденная ошибка. Обратитесь к администратору.");
        }
    }

    private static async Task WriteProblemDetailsAsync(HttpContext context, int statusCode, string title, string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problem);
    }
}
