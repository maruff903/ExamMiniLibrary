using Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public abstract class BaseApiController : ControllerBase
{
    protected IActionResult FromResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Error(result);
    }

    protected IActionResult NoContentFromResult(Result<bool> result)
    {
        return result.IsSuccess ? NoContent() : Error(result);
    }

    protected IActionResult CreatedFromResult<T>(
        Result<T> result,
        string actionName,
        Func<T, object> routeValues)
    {
        return result.IsSuccess
            ? CreatedAtAction(actionName, routeValues(result.Value!), result.Value)
            : Error(result);
    }

    private IActionResult Error<T>(Result<T> result)
    {
        var body = new { message = result.Error };

        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(body),
            ErrorType.Conflict => Conflict(body),
            _ => BadRequest(body)
        };
    }
}
