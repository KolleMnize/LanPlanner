using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Domain.Ranking;

public sealed record RankingEntry(
    GameModeId GameModeId,
    string? GameName,        // null = nicht mehr vorhanden
    string? GameModeName,    // null = nicht mehr vorhanden
    double? AverageStars,    // null = unbewertet
    int RatingCount,
    int UpVotes,
    int DownVotes,
    int VetoCount,
    VoteDirection? MyVote,   // null = nicht abgestimmt
    bool VetoedByMe)
{
    public int Score => UpVotes - DownVotes;
    public bool IsInLibrary => GameName is not null;
}
