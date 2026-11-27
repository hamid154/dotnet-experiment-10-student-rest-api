using System.Net;
using System.Text.Json;

namespace StudentApi.Middleware;

// ExceptionHandlingMiddleware - global error handler.
// Any unhandled exception thrown by a controller is caught here and
// returned as a clean JSON error response (500 Internal Server Error)
// instead of an HTML error page. It must be the FIRST middleware
// registered so it wraps the whole pipeline.
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var error = new
            {
                statusCode = 500,
                message = "An unexpected error occurred. Please try again later.",
                detail = ex.Message
            };
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(error));
        }
    }
}
