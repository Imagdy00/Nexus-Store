using System.Net;
using System.Text.Json;
using Nexus.API.Errors;

namespace Nexus.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next; // الطلب اللي عليه الدور
        _logger = logger; // عشان نسجل الخطأ في الـ Log
        _env = env; // عشان نعرف إحنا في Development ولا Production
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context); // حاول تشغل الطلب عادي
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message); // سجل الخطأ عندنا

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500

            // لو إحنا في الـ Development رجع الـ StackTrace، لو في الـ Production رجع رسالة بسيطة
            var response = _env.IsDevelopment()
                ? new ApiException((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace?.ToString())
                : new ApiResponse((int)HttpStatusCode.InternalServerError);

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(response, options);

            await context.Response.WriteAsync(json);
        }
    }
}