using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.Fakes;

public class FakeActorProvider : IActorProvider
{
    public ErrorOr<Actor> ActorToReturn { get; set; } = new Actor(UserId.New(), IsAdmin: false);

    public Task<ErrorOr<Actor>> GetActor(CancellationToken ct = default)
        => Task.FromResult(ActorToReturn);
}
