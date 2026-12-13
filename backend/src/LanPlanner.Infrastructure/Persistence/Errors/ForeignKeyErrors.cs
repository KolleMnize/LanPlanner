using ErrorOr;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using Npgsql;

namespace LanPlanner.Infrastructure.Persistence.Errors;

internal static class ForeignKeyErrors
{
    public static Error? Translate(string? sqlState, string? constraintName)
    {
        return sqlState switch
        {
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_game_ratings_games_GameId" => GameErrors.NotFound,
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_game_owners_games_GameId" => GameErrors.NotFound,
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_lan_party_participants_lan_parties_LanPartyId" => LanPartyErrors.NotFound,
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_lan_party_proposals_lan_parties_LanPartyId" => LanPartyErrors.NotFound,
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_lan_party_vetos_lan_party_proposals_LanPartyId_GameModeId" => LanPartyErrors.GameModeNotProposed,
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_lan_party_votes_lan_party_proposals_LanPartyId_GameModeId" => LanPartyErrors.GameModeNotProposed,
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_lan_party_vetos_lan_party_participants_LanPartyId_UserId" => LanPartyErrors.NotAParticipant,
            PostgresErrorCodes.ForeignKeyViolation when constraintName == "FK_lan_party_votes_lan_party_participants_LanPartyId_UserId" => LanPartyErrors.NotAParticipant,
            _ => null
        };
    }

}