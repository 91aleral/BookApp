using BookAPI.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace BookAPI.Server.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    private sealed record ErrorResponse(int Status, string Title, string Detail);

    protected ActionResult HandleResult(Result result)
    {
        if (result.ErrorType == ErrorType.None)
            return NoContent();

        var statusCode = result.ErrorType switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        var title = result.ErrorType switch
        {
            ErrorType.NotFound => "Resource not found",
            ErrorType.Validation => "Validation failed",
            ErrorType.Conflict => "Conflict",
            _ => "Internal server error"
        };

        var response = new ErrorResponse(
            Status: statusCode,
            Title: title,
            Detail: result.ErrorMessage ?? "An unexpected error occurred.");

        return statusCode switch
        {
            StatusCodes.Status400BadRequest => BadRequest(response),
            StatusCodes.Status404NotFound => NotFound(response),
            StatusCodes.Status409Conflict => Conflict(response),
            _ => StatusCode(statusCode, response)
        };
    }

    protected ActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess && result.Value is not null)
            return Ok(result.Value);

        return HandleResult(new Result(result.IsSuccess, result.ErrorMessage, result.ErrorType));
    }
}

