namespace LanPlanner.Application.Features.LanParties.GetLanPartyRanking;

/// <summary>
/// Represents a ranking entry for a game mode within a LAN party.
/// </summary>
/// <param name="GameModeId">The unique identifier of the game mode.</param>
/// <param name="GameName">The name of the game.</param>
/// <param name="GameModeName">The name of the game mode.</param>
/// <param name="AverageStars">The average star rating for the game mode.</param>
/// <param name="RatingCount">The number of ratings for the game mode.</param>
/// <param name="OwnerCount">The number of participants of the LAN party who own the game.</param>
/// <param name="ParticipantCount">The number of participants of the LAN party.</param>
/// <param name="UpVotes">The number of upvotes for the game mode.</param>
/// <param name="DownVotes">The number of downvotes for the game mode.</param>
/// <param name="Score">The score of the game mode.</param>
/// <param name="IsInLibrary">Indicates whether the game is in the user's library.</param>
/// <param name="VetoCount">The number of vetoes for the game mode.</param>
/// <param name="MyVote">The user's vote for the game mode, if any.</param>
/// <param name="VetoedByMe">Indicates whether the user has vetoed the game mode.</param>
public record RankingEntryDto(
    Guid GameModeId, string? GameName, string? GameModeName,
    double? AverageStars, int RatingCount,
    int OwnerCount, int ParticipantCount,
    int UpVotes, int DownVotes, int Score, bool IsInLibrary,
    int VetoCount, int? MyVote, bool VetoedByMe);
