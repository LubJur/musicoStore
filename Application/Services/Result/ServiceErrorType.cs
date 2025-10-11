namespace Application.Services.Result;

public enum ServiceErrorType
{
    None,
    NotFound,
    BadRequest,
    Conflict,
    Unauthorized,
    InternalError
}