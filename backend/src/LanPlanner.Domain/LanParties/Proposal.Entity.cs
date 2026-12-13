using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Domain.LanParties;

public class Proposal
{
    private List<Vote> _votes = [];
    private List<Veto> _vetos = [];

    public required GameModeId GameModeId { get; init; }
    internal IReadOnlyList<Vote> Votes => _votes.AsReadOnly();
    internal IReadOnlyList<Veto> Vetos => _vetos.AsReadOnly();

    private Proposal() { } // Required by EF Core or other ORMs

    internal static Proposal Create(GameModeId gameModeId)
        => new Proposal { GameModeId = gameModeId };

    internal void AddVote(Vote vote)
        => _votes.Add(vote);

    internal void RemoveVote(Vote vote)
        => _votes.Remove(vote);
    internal Vote? FindVote(UserId userId)
        => _votes.FirstOrDefault(v => v.UserId == userId);
    internal void AddVeto(UserId userId)
        => _vetos.Add(new Veto(userId));
    internal bool HasVetoFrom(UserId userId)
        => _vetos.Any(v => v.UserId == userId);
    internal void RemoveVeto(UserId userId)
        => _vetos.RemoveAll(v => v.UserId == userId);
}
