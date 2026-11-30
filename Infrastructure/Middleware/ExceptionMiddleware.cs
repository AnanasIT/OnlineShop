using System.Text.Json;
using Azure;
namespace OnlineShop.Infrastructure.Middleware;

public class ExceptionMiddleware(RequestDelegate next,
                                ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await next(ctx); // вызов следующего middleware компонента
        }

        catch (Exception ex)
        {
            logger.LogError(ex, $"Unhandled exception on {ctx.Request.Method} {ctx.Request.Path}");

            if (ctx.Response.HasStarted) { // заголовки ответа уже отпрпавены клиенту
                logger.LogWarning("Response already started, cannot write error");
                return;
            }

            ctx.Response.Clear(); // сбрасывает заголовки и тело овтета
            ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
            ctx.Response.ContentType = "application/json";

            var payload = new // формирование тела ответа ошибки
            {
                error = "Внутренняя ошибка сервера",
                traceId = ctx.TraceIdentifier   // для поиска в логах
            };

            await ctx.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }
}