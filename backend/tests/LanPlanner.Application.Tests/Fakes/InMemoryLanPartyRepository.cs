using ErrorOr;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Tests.Fakes;

public class InMemoryLanPartyRepository(params LanParty[] initialLanParties) : ILanPartyRepository
{
    private readonly List<LanParty> lanParties = [.. initialLanParties];
    public IReadOnlyList<LanParty> LanParties => lanParties;

    public Error? CreateError { get; set; }
    public Error? GetByIdError { get; set; }
    public Error? RemoveError { get; set; }

    public async Task<ErrorOr<Success>> Create(LanParty aggregate, CancellationToken cancellationToken)
    {
        if (CreateError is not null)
            return CreateError.Value;

        lanParties.Add(aggregate);
        return Result.Success;
    }

    public async Task<ErrorOr<LanParty>> GetById(LanPartyId id, CancellationToken cancellationToken)
    {
        if (GetByIdError is not null)
            return GetByIdError.Value;

        var lanParty = lanParties.FirstOrDefault(g => g.Id == id);
        return lanParty is not null ? lanParty : LanPartyErrors.NotFound;
    }

    public async Task<ErrorOr<Success>> Remove(LanParty aggregate, CancellationToken cancellationToken)
    {
        if (RemoveError is not null)
            return RemoveError.Value;

        lanParties.Remove(aggregate);
        return Result.Success;
    }
}