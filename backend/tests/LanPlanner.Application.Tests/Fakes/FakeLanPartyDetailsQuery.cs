using ErrorOr;
using LanPlanner.Application.Features.LanParties;
using LanPlanner.Application.Features.LanParties.GetLanParty;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Tests.Fakes;

public class FakeLanPartyDetailsQuery(params LanPartyDto[] lanParties) : ILanPartyDetailsQuery
{
    public Error? GetByIdError { get; set; }
    public int GetByIdCalls { get; private set; }
    public LanPartyId? ReceivedLanPartyId { get; private set; }

    public async Task<ErrorOr<LanPartyDto>> GetById(LanPartyId lanPartyId, CancellationToken cancellationToken)
    {
        GetByIdCalls++;
        ReceivedLanPartyId = lanPartyId;

        if (GetByIdError is not null)
            return GetByIdError.Value;

        var lanParty = lanParties.FirstOrDefault(lp => lp.Id == lanPartyId.Value);
        if (lanParty is null)
            return LanPartyErrors.NotFound;

        return lanParty;
    }
}
