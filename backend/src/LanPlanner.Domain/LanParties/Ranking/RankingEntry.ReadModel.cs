using LanPlanner.Domain.Games;

namespace LanPlanner.Domain.LanParties.Ranking;

/// <summary>
/// Represents a ranking entry in the context of a LAN party, including game details, rating information, and user-specific vote data.
/// </summary>
/// <param name="GameModeId">The unique identifier of the game mode.</param>
/// <param name="GameName">The name of the game.</param>
/// <param name="GameModeName">The name of the game mode.</param>
/// <param name="AverageStars">The average star rating of the game.</param>
/// <param name="RatingCount">The total number of ratings.</param>
/// <param name="OwnerCount">The number of participants of the LAN party who own the game.</param>
/// <param name="ParticipantCount">The number of participants of the LAN party.</param>
/// <param name="UpVotes">The number of upvotes.</param>
/// <param name="DownVotes">The number of downvotes.</param>
/// <param name="VetoCount">The number of vetoes.</param>
/// <param name="MyVote">The vote direction of the current user.</param>
/// <param name="VetoedByMe">Indicates whether the current user has vetoed the entry.</param>
public sealed record RankingEntry(
    GameModeId GameModeId,
    string? GameName,        // null = nicht mehr vorhanden
    string? GameModeName,    // null = nicht mehr vorhanden
    double? AverageStars,    // null = unbewertet
    int RatingCount,
    int OwnerCount,          // 0 = kein Besitzer oder nicht mehr vorhanden
    int ParticipantCount,
    int UpVotes,
    int DownVotes,
    int VetoCount,
    VoteDirection? MyVote,   // null = nicht abgestimmt
    bool VetoedByMe)
{
    /// <summary>
    /// Calculates the score of the ranking entry as the difference between upvotes and downvotes.
    /// </summary>
    public int Score => UpVotes - DownVotes;

    /// <summary>
    /// Indicates whether the game is still present in the library.
    /// </summary>
    public bool IsInLibrary => GameName is not null;
}
