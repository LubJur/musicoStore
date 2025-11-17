using Application.Abstractions;
using DataAccessLayer.Data;
using Domain.Models;

namespace WebAPI.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task Invoke(HttpContext context, MusicoDbContext dbContext, IUserContext userContext)
    {
        var requestTime = DateTime.UtcNow;

        await next(context);

        var log = new RequestLog
        {
            Timestamp = requestTime,
            Method = context.Request.Method,
            Path = context.Request.Path,
            StatusCode = context.Response.StatusCode,
            UserId = userContext.UserId,
            UserName = userContext.UserName,
            ClientIp = context.Connection.RemoteIpAddress?.ToString()
        };

        dbContext.RequestLogs.Add(log);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Logged request to DB: {Method} {Path} [{StatusCode}]",
            log.Method, log.Path, log.StatusCode);
    }
}