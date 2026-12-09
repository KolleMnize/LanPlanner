using LanPlanner.Api.Extensions;
using LanPlanner.Application.Features.Games.CreateGame;
using LanPlanner.Application.Features.Games.GetGame;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanPlanner.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/games")]
public class GamesController(CreateGameHandler createGameHandler, GetGameHandler getGameHandler) : ControllerBase
{
    [HttpPost(Name = "CreateGame")]
    public async Task<IActionResult> Create([FromBody] CreateGameRequest request, CancellationToken ct)
    {
        var result = await createGameHandler.Handle(new CreateGameCommand(request.Name!, request.MaxPlayers), ct);
        return result.ToCreatedAtAction(this, nameof(GetById), r => new { id = r.GameId });
    }

    [HttpGet("{id:guid}", Name = "GetGame")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await getGameHandler.Handle(new GetGameQuery(id), ct);
        return result.ToProblemDetails(this);
    }
}