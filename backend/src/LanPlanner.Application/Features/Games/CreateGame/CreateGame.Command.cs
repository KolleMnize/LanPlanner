using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.CreateGame;

public record CreateGameCommand(string Name, int MaxPlayers) : ICommand<CreateGameCommandResult>;
public record CreateGameRequest(string? Name, int? MaxPlayers);