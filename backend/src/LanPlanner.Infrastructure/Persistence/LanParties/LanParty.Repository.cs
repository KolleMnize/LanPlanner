using ErrorOr;
using LanPlanner.Domain.LanParties;
using LanPlanner.Infrastructure.Persistence.Base;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Infrastructure.Persistence.LanParties;

internal class LanPartyRepository(ILogger<LanPartyRepository> logger, LanPlannerDbContext dbContext) : BaseRepository<LanParty, LanPartyId>(logger, dbContext), ILanPartyRepository
{
    public override async Task<ErrorOr<LanParty>> GetById(LanPartyId id, CancellationToken cancellationToken)
    {
        var result = await base.GetById(id, cancellationToken);
        if (result.IsError && result.FirstError.Type == ErrorType.NotFound)
            return LanPartyErrors.NotFound;
        return result;
    }
}