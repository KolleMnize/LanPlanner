using LanPlanner.Api.Extensions;
using LanPlanner.Application.Features.Users.GetCurrentUser;
using LanPlanner.Application.Features.Users.RegisterUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanPlanner.Api.Controllers;

[ApiController]
[Produces("application/json")]
[Authorize]
[Route("api/users")]
public class UserManagementController(GetCurrentUserHandler getCurrentUserHandler, RegisterUserHandler registerUserHandler) : ControllerBase
{
    [HttpGet("me", Name = "GetCurrentUser")]
    [ProducesResponseType<GetCurrentUserQueryResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrentUser(CancellationToken ct)
    {
        var result = await getCurrentUserHandler.Handle(new GetCurrentUserQuery(), ct);
        return result.ToOk(this);
    }

    [HttpPost("me", Name = "RegisterUser")]
    [ProducesResponseType<RegisterUserCommandResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request, CancellationToken ct)
    {
        var result = await registerUserHandler.Handle(
            new RegisterUserCommand(request.Name ?? string.Empty), ct);
        return result.ToOk(this);
    }
}
