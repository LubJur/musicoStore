using System.Net;
using System.Security.Claims;

namespace WebAPI.Middleware;

public class TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        var auth = context.Request.Headers.Authorization.FirstOrDefault();
        if (auth is "Bearer YourHardcodedToken")
        {
            var claims = new[]
            {
                new Claim("sub", "1"),
                new Claim(ClaimTypes.Name, "DemoUser")
            };

            context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "DemoToken"));

            await next(context);
            return;
        }

        logger.LogInformation("Unauthorized request: {RequestMethod} {RequestPath}", context.Request.Method,
            context.Request.Path);
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
    }
}