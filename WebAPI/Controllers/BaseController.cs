using Application.Services.Result;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected IActionResult FromServiceErrorResult<T>(ServiceResult<T> result)
    {
        return result.ErrorType switch
        {
            ServiceErrorType.NotFound => NotFound(result.ErrorMessage),
            ServiceErrorType.BadRequest => BadRequest(result.ErrorMessage),
            ServiceErrorType.Conflict => Conflict(result.ErrorMessage),
            ServiceErrorType.Unauthorized => Unauthorized(result.ErrorMessage),
            _ => StatusCode(500, result.ErrorMessage ?? "Internal server error")
        };
    }
}