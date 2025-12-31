using Application.Abstractions;
using DataAccessLayer.Data;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace WebAPI.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task Invoke(HttpContext context, MusicoDbContext dbContext, IUserContext userContext)
    {
        var requestTime = DateTime.UtcNow;
        var source = context.Request.Path.StartsWithSegments("/api") ? "API" : "MVC";
        await next(context);

        var log = new RequestLog
        {
            Timestamp = requestTime,
            Source = source,
            Method = context.Request.Method,
            Path = context.Request.Path,
            StatusCode = context.Response.StatusCode,
            UserId = userContext.UserId,
            UserName = userContext.UserName,
            ClientIp = context.Connection.RemoteIpAddress?.ToString()
        };

        dbContext.RequestLogs.Add(log);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Logged request to DB: {Source} {Method} {Path} [{StatusCode}]",
            log.Source, log.Method, log.Path, log.StatusCode);
    }
}