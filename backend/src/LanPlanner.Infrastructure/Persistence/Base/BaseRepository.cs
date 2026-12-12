using ErrorOr;
using LanPlanner.Domain.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Infrastructure.Persistence.Base;

internal abstract class BaseRepository<TAggregate, TId>(ILogger<BaseRepository<TAggregate, TId>> logger, LanPlannerDbContext dbContext)
    : IBaseRepository<TAggregate, TId>
    where TAggregate : Aggregate<TId>
    where TId : AggregateId
{
    internal LanPlannerDbContext DbContext { get; } = dbContext;

    public async Task<ErrorOr<Success>> Create(TAggregate entity, CancellationToken cancellationToken = default)
    {
        try
        {
            await DbContext.Set<TAggregate>().AddAsync(entity, cancellationToken);
            return Result.Success;
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to create an Aggregate.");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while attempting to create an Aggregate.");
            return Error.Unexpected("Repository.UnexpectedError", "An error occurred while attempting to create an Aggregate.");
        }
    }

    public virtual async Task<ErrorOr<TAggregate>> GetById(TId id, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await DbContext.Set<TAggregate>().FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

            if (entity is null)
                return Error.NotFound("Repository.NotFound", "The entity with the specified ID was not found.");

            return entity;
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to retrieve an Aggregate by ID.");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while attempting to retrieve an Aggregate by ID.");
            return Error.Unexpected("Repository.UnexpectedError", "An error occurred while attempting to retrieve an Aggregate by ID.");
        }
    }

    public async Task<ErrorOr<Success>> Remove(TAggregate aggregate, CancellationToken cancellationToken)
    {
        try
        {
            DbContext.Set<TAggregate>().Remove(aggregate);
            return Result.Success;
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to remove an Aggregate.");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while attempting to remove an Aggregate.");
            return Error.Unexpected("Repository.UnexpectedError", "An error occurred while attempting to remove an Aggregate.");
        }
    }
}