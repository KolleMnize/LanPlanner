using LanPlanner.Api.Extensions;
using LanPlanner.Application.Features.Games.AddGameMode;
using LanPlanner.Application.Features.Games.ChangeGameModeMaxPlayers;
using LanPlanner.Application.Features.Games.CreateGame;
using LanPlanner.Application.Features.Games.GetGame;
using LanPlanner.Application.Features.Games.RenameGame;
using LanPlanner.Application.Features.Games.RenameGameMode;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LanPlanner.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/games")]
public class GamesController(
    CreateGameHandler createGameHandler,
    GetGameHandler getGameHandler,
    RenameGameHandler renameGameHandler,
    AddGameModeHandler addGameModeHandler,
    RenameGameModeHandler renameGameModeHandler,
    ChangeGameModeMaxPlayersHandler changeGameModeMaxPlayersHandler) : ControllerBase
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

    [HttpPatch("{id:guid}/rename", Name = "RenameGame")]
    public async Task<IActionResult> RenameGame(Guid id, [FromBody] RenameGameRequest request, CancellationToken ct)
    {
        var result = await renameGameHandler.Handle(new RenameGameCommand(id, request.Name!), ct);
        return result.ToNoContent(this);
    }

    [HttpPost("{id:guid}/game-modes", Name = "AddGameMode")]
    public async Task<IActionResult> AddGameMode(Guid id, [FromBody] AddGameModeRequest request, CancellationToken ct)
    {
        var result = await addGameModeHandler.Handle(new AddGameModeCommand(id, request.GameModeName!, request.MaxPlayers), ct);
        return result.ToCreatedAtAction(this, nameof(AddGameMode), r => new { id = r.GameModeId });
    }

    [HttpPatch("{id:guid}/game-modes/{gameModeId:guid}/rename", Name = "RenameGameMode")]
    public async Task<IActionResult> RenameGameMode(Guid id, Guid gameModeId, [FromBody] RenameGameModeRequest request, CancellationToken ct)
    {
        var result = await renameGameModeHandler.Handle(new RenameGameModeCommand(id, gameModeId, request.NewGameModeName!), ct);
        return result.ToNoContent(this);
    }

    [HttpPatch("{id:guid}/game-modes/{gameModeId:guid}/max-players", Name = "ChangeGameModeMaxPlayers")]
    public async Task<IActionResult> ChangeGameModeMaxPlayers(Guid id, Guid gameModeId, [FromBody] ChangeGameModeMaxPlayersRequest request, CancellationToken ct)
    {
        var result = await changeGameModeMaxPlayersHandler.Handle(new ChangeGameModeMaxPlayersCommand(id, gameModeId, request.MaxPlayers), ct);
        return result.ToNoContent(this);
    }
}