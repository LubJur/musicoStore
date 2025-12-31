namespace Domain.Models;

public class RequestLog
{
    public int Id { get; set; }
    public string? Source { get; set; }
    public DateTime Timestamp { get; set; }
    public string Method { get; set; } = default!;
    public string Path { get; set; } = default!;
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public int StatusCode { get; set; }
    public string? ClientIp { get; set; }
}