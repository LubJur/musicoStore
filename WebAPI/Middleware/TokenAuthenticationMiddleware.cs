using System.Net;

namespace Application.Middleware;

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;

    public TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var auth = context.Request.Headers.Authorization.FirstOrDefault();
        if (auth is "Bearer YourHardcodedToken")
        {
            await _next(context);
            return;
        }

        _logger.LogInformation("Unauthorized request: {RequestMethod} {RequestPath}", context.Request.Method,
            context.Request.Path);
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
    }
}