using System.Net;
using System.Text.Json;

namespace Todolist.Api.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;
        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An unexpected error occurred.");
                context.Response.StatusCode = 500;
                // await context.Response.WriteAsync("An unexpected error occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext httpContent, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError;// 500

            if (exception is ArgumentException) code = HttpStatusCode.BadRequest;

            var errorResponse = new
            {
                StatusCode = (int)code,
                Message = exception.Message,
                Detail = exception.InnerException?.Message,
                Path = httpContent.Request.Path
            };

            var payload = JsonSerializer.Serialize(errorResponse);
            httpContent.Response.ContentType = "application/json";
            httpContent.Response.StatusCode = (int)code;

            return httpContent.Response.WriteAsync(payload);
        }
    }
}
