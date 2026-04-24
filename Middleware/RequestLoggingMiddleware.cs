namespace UserManagementApi.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        logger.LogInformation(
            "Incoming request: {Method} {Path} at {Timestamp}",
            context.Request.Method,
            context.Request.Path,
            DateTime.UtcNow);

        await next(context);

        logger.LogInformation(
            "Outgoing response: {StatusCode} for {Method} {Path}",
            context.Response.StatusCode,
            context.Request.Method,
            context.Request.Path);
    }
}
