using System.Net;
using System.Text.Json;

namespace FoodAdminPanel.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred.");

                // If it's an API request, return JSON
                if (IsApiRequest(context))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    context.Response.ContentType = "application/json";
                    var errorResponse = JsonSerializer.Serialize(new { message = ex.Message });
                    await context.Response.WriteAsync(errorResponse);
                }
                else
                {
                    // For normal MVC, redirect to /Home/Error
                    context.Items["Exception"] = ex;
                    context.Response.Redirect("/Home/Error");
                }
            }
        }

        private bool IsApiRequest(HttpContext context)
        {
            return context.Request.Path.StartsWithSegments("/api");
        }
    }
}
