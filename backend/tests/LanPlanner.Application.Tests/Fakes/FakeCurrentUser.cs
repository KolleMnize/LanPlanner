using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Tests.Fakes;

public sealed class FakeCurrentUser : ICurrentUser
{
    public string? Email { get; set; }
}
