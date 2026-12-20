using LanPlanner.Api.Extensions;
using LanPlanner.Application.Features.Games.AddGameMode;
using LanPlanner.Application.Features.Games.ChangeGameModeMaxPlayers;
using LanPlanner.Application.Features.Games.CreateGame;
using LanPlanner.Application.Features.Games.DeleteGame;
using LanPlanner.Application.Features.Games.GetGame;
using LanPlanner.Application.Features.Games.RateGame;
using LanPlanner.Application.Features.Games.RemoveGameMode;
using LanPlanner.Application.Features.Games.ChangeGameRating;
using LanPlanner.Application.Features.Games.RemoveGameRating;
using LanPlanner.Application.Features.Games.ReportGameOwnership;
using LanPlanner.Application.Features.Games.WithdrawGameOwnership;
using LanPlanner.Application.Features.Games.RenameGame;
using LanPlanner.Application.Features.Games.RenameGameMode;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LanPlanner.Application.Features.Games.GetGameCatalog;

namespace LanPlanner.Api.Controllers;

[ApiController]
[Produces("application/json")]
[Authorize]
[Route("api/games")]
public class GamesController(
    CreateGameHandler createGameHandler,
    GetGameHandler getGameHandler,
    RenameGameHandler renameGameHandler,
    AddGameModeHandler addGameModeHandler,
    RenameGameModeHandler renameGameModeHandler,
    ChangeGameModeMaxPlayersHandler changeGameModeMaxPlayersHandler,
    RemoveGameModeHandler removeGameModeHandler,
    DeleteGameHandler deleteGameHandler,
    RateGameHandler rateGameHandler,
    ChangeGameRatingHandler changeGameRatingHandler,
    RemoveGameRatingHandler removeGameRatingHandler,
    ReportGameOwnershipHandler reportGameOwnershipHandler,
    WithdrawGameOwnershipHandler withdrawGameOwnershipHandler,
    GetGameCatalogHandler getGameCatalogHandler
    ) : ControllerBase
{

    [HttpPost(Name = "CreateGame")]
    [ProducesResponseType<CreateGameCommandResult>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateGameRequest request, CancellationToken ct)
    {
        var result = await createGameHandler.Handle(new CreateGameCommand(request.Name!, request.MaxPlayers), ct);
        return result.ToCreatedAtAction(this, nameof(GetById), r => new { id = r.GameId });
    }

    [HttpGet("{id:guid}", Name = "GetGame")]
    [ProducesResponseType<GetGameQueryResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await getGameHandler.Handle(new GetGameQuery(id), ct);
        return result.ToOk(this);
    }

    [HttpGet(Name = "GetGameCatalog")]
    [ProducesResponseType<GetGameCatalogQueryResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGameCatalog(CancellationToken ct)
    {
        var result = await getGameCatalogHandler.Handle(new GetGameCatalogQuery(), ct);
        return result.ToOk(this);
    }

    [HttpPut("{id:guid}/name", Name = "RenameGame")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RenameGame(Guid id, [FromBody] RenameGameRequest request, CancellationToken ct)
    {
        var result = await renameGameHandler.Handle(new RenameGameCommand(id, request.Name!), ct);
        return result.ToNoContent(this);
    }

    [HttpPost("{id:guid}/modes", Name = "AddGameMode")]
    [ProducesResponseType<AddGameModeCommandResult>(StatusCodes.Status201Created)]
    public async Task<IActionResult> AddGameMode(Guid id, [FromBody] AddGameModeRequest request, CancellationToken ct)
    {
        var result = await addGameModeHandler.Handle(new AddGameModeCommand(id, request.GameModeName!, request.MaxPlayers), ct);
        return result.ToCreatedAtAction(this, nameof(GetById), r => new { id });
    }

    [HttpPut("{id:guid}/modes/{gameModeId:guid}/name", Name = "RenameGameMode")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RenameGameMode(Guid id, Guid gameModeId, [FromBody] RenameGameModeRequest request, CancellationToken ct)
    {
        var result = await renameGameModeHandler.Handle(new RenameGameModeCommand(id, gameModeId, request.NewGameModeName!), ct);
        return result.ToNoContent(this);
    }

    [HttpPut("{id:guid}/modes/{gameModeId:guid}/max-players", Name = "ChangeGameModeMaxPlayers")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeGameModeMaxPlayers(Guid id, Guid gameModeId, [FromBody] ChangeGameModeMaxPlayersRequest request, CancellationToken ct)
    {
        var result = await changeGameModeMaxPlayersHandler.Handle(new ChangeGameModeMaxPlayersCommand(id, gameModeId, request.MaxPlayers), ct);
        return result.ToNoContent(this);
    }

    [HttpDelete("{id:guid}/modes/{gameModeId:guid}", Name = "RemoveGameMode")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveGameMode(Guid id, Guid gameModeId, CancellationToken ct)
    {
        var result = await removeGameModeHandler.Handle(new RemoveGameModeCommand(id, gameModeId), ct);
        return result.ToNoContent(this);
    }

    [HttpDelete("{id:guid}", Name = "DeleteGame")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteGame(Guid id, CancellationToken ct)
    {
        var result = await deleteGameHandler.Handle(new DeleteGameCommand(id), ct);
        return result.ToNoContent(this);
    }

    [HttpPost("{id:guid}/my-rating", Name = "RateGame")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RateGame(Guid id, [FromBody] RateGameRequest request, CancellationToken ct)
    {
        var result = await rateGameHandler.Handle(new RateGameCommand(id, request.Stars), ct);
        return result.ToNoContent(this);
    }

    [HttpPut("{id:guid}/my-rating", Name = "ChangeGameRating")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeGameRating(Guid id, [FromBody] ChangeGameRatingRequest request, CancellationToken ct)
    {
        var result = await changeGameRatingHandler.Handle(new ChangeGameRatingCommand(id, request.NewStars), ct);
        return result.ToNoContent(this);
    }

    [HttpDelete("{id:guid}/my-rating", Name = "RemoveGameRating")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveGameRating(Guid id, CancellationToken ct)
    {
        var result = await removeGameRatingHandler.Handle(new RemoveGameRatingCommand(id), ct);
        return result.ToNoContent(this);
    }

    [HttpPut("{id:guid}/my-ownership", Name = "ReportGameOwnership")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ReportGameOwnership(Guid id, CancellationToken ct)
    {
        var result = await reportGameOwnershipHandler.Handle(new ReportGameOwnershipCommand(id), ct);
        return result.ToNoContent(this);
    }

    [HttpDelete("{id:guid}/my-ownership", Name = "WithdrawGameOwnership")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> WithdrawGameOwnership(Guid id, CancellationToken ct)
    {
        var result = await withdrawGameOwnershipHandler.Handle(new WithdrawGameOwnershipCommand(id), ct);
        return result.ToNoContent(this);
    }
}