using System.Globalization;
using LanPlanner.Domain.Ranking;

namespace LanPlanner.Domain.LanParties.Events;

/// <summary>
/// Provides sorting functionality for ranking entries in a LAN party context.
/// </summary>
public static class LanPartyRanking
{
    /// <summary>
    /// Compares strings using German culture rules, ignoring case.
    /// </summary>
    private static readonly StringComparer GermanNameComparer =
          StringComparer.Create(CultureInfo.GetCultureInfo("de-DE"), ignoreCase: true);

    /// <summary>
    /// Sorts the given ranking entries according to the defined criteria.
    /// </summary>
    /// <param name="entries">The ranking entries to sort.</param>
    /// <returns>The sorted ranking entries.</returns>
    public static IReadOnlyList<RankingEntry> Sort(IEnumerable<RankingEntry> entries)
    {
        return entries
            .OrderByDescending(e => e.IsInLibrary)
            .ThenByDescending(e => e.Score)
            .ThenByDescending(e => e.AverageStars ?? double.MinValue)
            .ThenBy(e => e.GameName, GermanNameComparer)
            .ThenBy(e => e.GameModeName, GermanNameComparer)
            .ThenBy(e => e.GameModeId.Value)
            .ToList();
    }
}
