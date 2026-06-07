using LiveScore.Data;
using LiveScore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace LiveScore.Middleware;

public class DynamicRoutingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IMemoryCache _cache;

    public DynamicRoutingMiddleware(RequestDelegate next, IMemoryCache cache)
    {
        _next = next;
        _cache = cache;
    }

    public async Task InvokeAsync(HttpContext context, AppDbContext db)
    {
        var path = context.Request.Path.Value?.TrimStart('/').ToLower();

        // Пропускаем статические файлы, API, SignalR
        if (string.IsNullOrEmpty(path) ||
            path.StartsWith("team/") ||
            path.StartsWith("api/") ||
            path == "score" ||
            path.Contains("."))
        {
            await _next(context);
            return;
        }

        // Пытаемся взять маршруты из кэша
        string cacheKey = "all_dynamic_routes";

        if (!_cache.TryGetValue(cacheKey, out Dictionary<string, DynamicRoute>? routes))
        {
            routes = await db.DynamicRoutes.ToDictionaryAsync(r => r.SourceUrl.TrimStart('/').ToLower());

            _cache.Set(cacheKey, routes, new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(10)));
        }

        // Ищем маршрут
        if (routes != null && routes.TryGetValue(path, out var route))
        {
            // Меняем Path на целевой контроллер/экшен
            context.Request.Path = $"/{route.TargetController}/{route.TargetAction}";

            // Парсим параметры из JSON
            if (!string.IsNullOrEmpty(route.Parameters))
            {
                // ИСПРАВЛЕНИЕ: Десериализуем в Dictionary<string, object>
                var parameters = JsonSerializer.Deserialize<Dictionary<string, object>>(route.Parameters);

                if (parameters != null)
                {
                    // Конвертируем все значения в строки
                    var stringParameters = parameters.ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value?.ToString() ?? ""
                    );

                    var query = Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString(
                        context.Request.QueryString.Value ?? "",
                        stringParameters);
                    context.Request.QueryString = new QueryString(query);
                }
            }

            Console.WriteLine($"[DynamicRoute] {path} -> {context.Request.Path}{context.Request.QueryString}");
        }

        await _next(context);
    }
}