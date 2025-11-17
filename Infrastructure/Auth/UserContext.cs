using Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Auth;

public class UserContext : IUserContext
{
    private readonly IHttpContextAccessor? _http;

    public UserContext(IHttpContextAccessor? http = null)
    {
        _http = http;
    }

    public string? UserId =>
        _http?.HttpContext?.User?.FindFirst("sub")?.Value;

    public string? UserName =>
        _http?.HttpContext?.User?.Identity?.Name;
}