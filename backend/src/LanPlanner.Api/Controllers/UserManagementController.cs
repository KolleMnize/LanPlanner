using LanPlanner.Api.Extensions;
using LanPlanner.Application.Features.Users.GetCurrentUser;
using LanPlanner.Application.Features.Users.RegisterUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanPlanner.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public class UserManagementController(GetCurrentUserHandler getCurrentUserHandler, RegisterUserHandler registerUserHandler) : ControllerBase
{
    [HttpGet("me", Name = "GetCurrentUser")]
    public async Task<IActionResult> GetCurrentUser(CancellationToken ct)
    {
        var result = await getCurrentUserHandler.Handle(new GetCurrentUserQuery(), ct);
        return result.ToProblemDetails(this);
    }

    [HttpPost("me", Name = "RegisterUser")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request, CancellationToken ct)
    {
        var result = await registerUserHandler.Handle(
            new RegisterUserCommand(request.Name ?? string.Empty), ct);
        return result.ToProblemDetails(this);
    }
}
