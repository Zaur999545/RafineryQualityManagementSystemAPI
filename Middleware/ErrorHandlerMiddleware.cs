using System.Net;
using System.Text.Json;

namespace RafineryQualityManamentSystemAPI.Middleware
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlerMiddleware> _logger;

        public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context); // Next middleware
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = new
                {
                    Message = "Server error occurred",
                    Details = ex.Message // Production-da bunu gizlədə bilərsən
                };

                var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
                await context.Response.WriteAsync(json);
            }
        }
    }
}
