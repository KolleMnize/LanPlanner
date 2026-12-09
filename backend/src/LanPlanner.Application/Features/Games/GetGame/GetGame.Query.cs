using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.GetGame;

public record GetGameQuery(Guid GameId) : IQuery<GetGameQueryResult>;
