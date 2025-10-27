using System.Diagnostics;

namespace WebAPI.Middleware;

public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        await next(context);

        stopwatch.Stop();

        logger.LogInformation("Request processed in {StopwatchElapsedMilliseconds} ms", stopwatch.ElapsedMilliseconds);
    }
}