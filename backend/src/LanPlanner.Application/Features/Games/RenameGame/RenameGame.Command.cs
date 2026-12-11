using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;

namespace LanPlanner.Application.Features.Games.RenameGame;

public record RenameGameCommand(Guid GameId, string NewName) : ICommand;
public record RenameGameRequest(string? Name);