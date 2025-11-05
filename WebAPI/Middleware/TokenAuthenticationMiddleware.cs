using System.Net;

namespace WebAPI.Middleware;

public class TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        var auth = context.Request.Headers.Authorization.FirstOrDefault();
        if (auth is "Bearer YourHardcodedToken")
        {
            await next(context);
            return;
        }

        logger.LogInformation("Unauthorized request: {RequestMethod} {RequestPath}", context.Request.Method,
            context.Request.Path);
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
    }
}