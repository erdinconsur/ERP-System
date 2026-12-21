using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace ErpApi.Middleware;

public class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ApiExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DbUpdateException ex)
        {
            context.Response.ContentType = "application/json";
            var lower = ex.InnerException?.Message.ToLowerInvariant() ?? ex.Message.ToLowerInvariant();

            if (lower.Contains("foreign key") || lower.Contains("constraint"))
            {
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    message = "Bu kayıt başka sipariş veya stok hareketleriyle ilişkili olduğu için silinemez/değiştirilemez."
                }));
                return;
            }

            if (lower.Contains("duplicate") || lower.Contains("unique"))
            {
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    message = "Aynı benzersiz kod/kayıt zaten mevcut."
                }));
                return;
            }

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                message = "Veritabanı kısıt kontrolü başarısız oldu."
            }));
        }
    }
}