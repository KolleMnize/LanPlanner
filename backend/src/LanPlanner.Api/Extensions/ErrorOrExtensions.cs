using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace LanPlanner.Api.Extensions;

public static class ErrorOrExtensions
{
    public static IActionResult ToProblemDetails<T>(this ErrorOr<T> result, ControllerBase controller)
    {
        if (!result.IsError)
            return controller.Ok(result.Value);

        return ToProblem(result.Errors, controller);
    }

    public static IActionResult ToCreatedAtAction<T>(
        this ErrorOr<T> result,
        ControllerBase controller,
        string actionName,
        Func<T, object> routeValues)
    {
        if (result.IsError)
            return ToProblem(result.Errors, controller);

        return controller.CreatedAtAction(actionName, routeValues(result.Value), result.Value);
    }

    public static IActionResult ToNoContent(this ErrorOr<Success> result, ControllerBase controller)
    {
        if (result.IsError)
            return ToProblem(result.Errors, controller);

        return controller.NoContent();
    }

    private static IActionResult ToProblem(List<Error> errors, ControllerBase controller)
    {
        var firstError = errors[0];

        var statusCode = firstError.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };

        if (errors.Count > 1)
        {
            return controller.Problem(
                statusCode: statusCode,
                title: "Es sind mehrere Fehler aufgetreten",
                extensions: new Dictionary<string, object?>
                {
                    ["errors"] = errors.Select(e => new { code = e.Code, message = e.Description })
                });
        }

        return controller.Problem(
            statusCode: statusCode,
            title: firstError.Code,
            detail: firstError.Description);
    }
}
