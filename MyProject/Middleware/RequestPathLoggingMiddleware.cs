namespace MyAwesomeApp.Middleware;

public class RequestPathLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestPathLoggingMiddleware> _logger;

    public RequestPathLoggingMiddleware(RequestDelegate next, ILogger<RequestPathLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Task 6: Log the request path
        _logger.LogInformation("Request Path: {Path}", context.Request.Path);
        await _next(context);
    }
}