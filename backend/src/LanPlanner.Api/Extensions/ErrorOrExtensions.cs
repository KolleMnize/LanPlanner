using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace LanPlanner.Api.Extensions;

/// <summary>
/// Translates <see cref="ErrorOr{TValue}"/> results returned by application handlers
/// into HTTP responses (<see cref="IActionResult"/>).
/// </summary>
/// <remarks>
/// <para>
/// Handlers never throw for expected failures; they return an <c>ErrorOr</c> that holds either
/// a value or a list of <see cref="Error"/>s. Controllers call one of the methods below so that
/// every endpoint maps results to status codes the same way, in one place.
/// </para>
/// <para>
/// Each method decides only what a <b>success</b> looks like (200, 201 or 204).
/// All failures go through <see cref="ToProblem"/>, which builds an RFC 9457 ProblemDetails
/// response and picks the status code from the <see cref="ErrorType"/> (see AGENTS.md §4).
/// </para>
/// </remarks>
public static class ErrorOrExtensions
{
    /// <summary>
    /// Returns <c>200 OK</c> with the value as body on success, otherwise a ProblemDetails response.
    /// </summary>
    /// <remarks>
    /// Use for queries and commands that return data without creating a new resource.
    /// <code>
    /// var result = await getGameHandler.Handle(new GetGameQuery(id), ct);
    /// return result.ToOk(this);
    /// </code>
    /// </remarks>
    /// <typeparam name="T">Type of the success value, serialized as the response body.</typeparam>
    /// <param name="result">Result of the handler.</param>
    /// <param name="controller">The calling controller; provides the response helpers (<c>Ok</c>, <c>Problem</c>).</param>
    /// <returns><c>200 OK</c> with <paramref name="result"/>'s value, or a ProblemDetails response (see <see cref="ToProblem"/>).</returns>
    public static IActionResult ToOk<T>(this ErrorOr<T> result, ControllerBase controller)
    {
        if (!result.IsError)
            return controller.Ok(result.Value);

        return ToProblem(result.Errors, controller);
    }

    /// <summary>
    /// Returns <c>201 Created</c> with a <c>Location</c> header and the value as body on success,
    /// otherwise a ProblemDetails response.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Use for commands that create a resource. The <c>Location</c> header tells the client
    /// where it can read the new resource with a GET request.
    /// </para>
    /// <para>
    /// ASP.NET Core builds that URL from the route template of the action named in
    /// <paramref name="actionName"/>, filling the template's placeholders with
    /// <paramref name="routeValues"/>. The named action must therefore be a <b>GET</b> endpoint,
    /// and the route values must match its placeholders (e.g. <c>{id}</c>). Naming a POST action
    /// yields a URL that answers GET with <c>405 Method Not Allowed</c>.
    /// </para>
    /// <code>
    /// // GetById has the route "api/games/{id}" → Location: api/games/&lt;new game id&gt;
    /// return result.ToCreatedAtAction(this, nameof(GetById), r => new { id = r.GameId });
    /// </code>
    /// </remarks>
    /// <typeparam name="T">Type of the success value (the command result), serialized as the response body.</typeparam>
    /// <param name="result">Result of the handler.</param>
    /// <param name="controller">The calling controller; provides <c>CreatedAtAction</c> and <c>Problem</c>.</param>
    /// <param name="actionName">Name of the GET action that returns the created resource; use <c>nameof(...)</c>.</param>
    /// <param name="routeValues">
    /// Builds the route values for <paramref name="actionName"/> from the success value,
    /// as an anonymous object whose property names match the route placeholders.
    /// Only called on success.
    /// </param>
    /// <returns><c>201 Created</c>, or a ProblemDetails response (see <see cref="ToProblem"/>).</returns>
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

    /// <summary>
    /// Returns <c>204 No Content</c> on success, otherwise a ProblemDetails response.
    /// </summary>
    /// <remarks>
    /// Use for commands that change state and return nothing 
    /// (handlers returning <c>ErrorOr&lt;Success&gt;</c> and <c>ErrorOr&lt;Deleted&gt;</c>).
    /// <code>
    /// var result = await renameGameHandler.Handle(new RenameGameCommand(id, request.Name!), ct);
    /// return result.ToNoContent(this);
    /// </code>
    /// </remarks>
    /// <param name="result">Result of the handler.</param>
    /// <param name="controller">The calling controller; provides <c>NoContent</c> and <c>Problem</c>.</param>
    /// <returns><c>204 No Content</c> without body, or a ProblemDetails response (see <see cref="ToProblem"/>).</returns>
    public static IActionResult ToNoContent<T>(this ErrorOr<T> result, ControllerBase controller)
    {
        if (result.IsError)
            return ToProblem(result.Errors, controller);

        return controller.NoContent();
    }

    /// <summary>
    /// Builds a ProblemDetails response (RFC 9457) from the errors of a failed result.
    /// </summary>
    /// <remarks>
    /// <para>The status code comes from the <see cref="ErrorType"/> of the <b>first</b> error:</para>
    /// <list type="table">
    ///   <item><term><see cref="ErrorType.Validation"/></term><description>400 Bad Request</description></item>
    ///   <item><term><see cref="ErrorType.Unauthorized"/></term><description>401 Unauthorized</description></item>
    ///   <item><term><see cref="ErrorType.Forbidden"/></term><description>403 Forbidden</description></item>
    ///   <item><term><see cref="ErrorType.NotFound"/></term><description>404 Not Found</description></item>
    ///   <item><term><see cref="ErrorType.Conflict"/></term><description>409 Conflict</description></item>
    ///   <item><term>anything else (<c>Unexpected</c>, <c>Failure</c>, custom)</term><description>500 Internal Server Error</description></item>
    /// </list>
    /// <para>The body has one of two shapes:</para>
    /// <list type="bullet">
    ///   <item>
    ///     <description>
    ///     <b>One error:</b> <c>title</c> = error code (e.g. <c>Game.NameAlreadyTaken</c>),
    ///     <c>detail</c> = error description.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///     <b>Several errors:</b> <c>title</c> = fixed summary text, no <c>detail</c>;
    ///     the extension field <c>errors</c> lists every error as <c>{ code, message }</c>.
    ///     The status code still comes from the first error only, even if later errors have other types.
    ///     </description>
    ///   </item>
    /// </list>
    /// <para>
    /// <c>controller.Problem</c> also adds the standard fields <c>type</c>, <c>status</c> and <c>traceId</c>.
    /// </para>
    /// </remarks>
    /// <param name="errors">The errors of the failed result. ErrorOr guarantees at least one.</param>
    /// <param name="controller">The calling controller; provides <c>Problem</c>.</param>
    /// <returns>An <see cref="ObjectResult"/> with a <see cref="ProblemDetails"/> body.</returns>
    private static IActionResult ToProblem(List<Error> errors, ControllerBase controller)
    {
        // Safe: a failed ErrorOr always contains at least one error.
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

        // Several errors (e.g. multiple validation failures): list them all in the "errors" extension field.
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

        // Single error: the code goes into "title" so clients can react to it, the description into "detail".
        return controller.Problem(
            statusCode: statusCode,
            title: firstError.Code,
            detail: firstError.Description);
    }
}
