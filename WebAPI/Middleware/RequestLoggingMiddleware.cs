namespace WebAPI.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        logger.LogInformation("Received request: {RequestMethod} {RequestPath}", context.Request.Method,
            context.Request.Path);

        await next(context);
    }
}