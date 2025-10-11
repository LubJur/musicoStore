namespace Application.Services.Result;

public class ServiceResult<T>
{
    public bool Success { get; set; } = true;
    public string? ErrorMessage { get; set; }
    public T? Data { get; set; }
    public ServiceErrorType ErrorType { get; set; } = ServiceErrorType.None;

    public static ServiceResult<T> Ok(T data) => new() { Success = true, Data = data };

    public static ServiceResult<T> Fail(ServiceErrorType type, string message) => new()
    {
        Success = false,
        ErrorType = type,
        ErrorMessage = message
    };
}