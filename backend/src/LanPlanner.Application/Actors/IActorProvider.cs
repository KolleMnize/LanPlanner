using ErrorOr;

namespace LanPlanner.Application.Actors;

public interface IActorProvider
{
    Task<ErrorOr<Actor>> GetActor(CancellationToken ct = default);
}
