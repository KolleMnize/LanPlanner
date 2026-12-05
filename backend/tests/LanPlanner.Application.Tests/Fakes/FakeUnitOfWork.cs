using ErrorOr;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Tests.Fakes;

public class FakeUnitOfWork : IUnitOfWork
{
    public int SaveChangesCalls { get; private set; } = 0;
    public Error? ErrorToReturn { get; set; }
    public async Task<ErrorOr<Success>> SaveChanges(CancellationToken cancellationToken)
    {
        SaveChangesCalls++;
        return ErrorToReturn is { } error ? error : Result.Success;
    }
}
