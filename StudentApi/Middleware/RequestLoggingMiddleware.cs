namespace StudentApi.Middleware;

// RequestLoggingMiddleware - logs every request's method, path and
// response status code to the console. It must run early in the pipeline
// so it sees the request before the controller handles it.
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Log the incoming request (method + path).
        _logger.LogInformation("Request: {Method} {Path}",
            context.Request.Method, context.Request.Path);

        // Let the rest of the pipeline (and the controller) run.
        await _next(context);

        // Log the response status code after the request is handled.
        _logger.LogInformation("Response: {Method} {Path} -> {StatusCode}",
            context.Request.Method, context.Request.Path,
            context.Response.StatusCode);
    }
}
