using ErrorOr;
using LanPlanner.Domain.SharedKernel;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using LanPlanner.Infrastructure.Persistence.Errors;

namespace LanPlanner.Infrastructure.Persistence;

internal sealed class EfUnitOfWork(ILogger<EfUnitOfWork> logger, LanPlannerDbContext dbContext, IDomainEventDispatcher dispatcher) : IUnitOfWork
{
    public async Task<ErrorOr<Success>> SaveChanges(CancellationToken cancellationToken)
    {
        var aggregates = dbContext.ChangeTracker.Entries<IAggregate>()
            .Select(entry => entry.Entity)
            .Where(aggregate => aggregate.DomainEvents.Count > 0)
            .ToList();
        var domainEvents = aggregates.SelectMany(a => a.DomainEvents).ToList();

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Operation was canceled while attempting to save changes.");
            throw;
        }
        catch (DbUpdateException ex)
        when (ex.InnerException is PostgresException pg
          && UniqueConstraintErrors.Translate(pg.SqlState, pg.ConstraintName) is { } error)
        {
            logger.LogInformation("Unique-Index {Constraint} verletzt.", pg.ConstraintName);
            return error;
        }
        catch (DbUpdateException ex)
        when (ex.InnerException is PostgresException pg
         && ForeignKeyErrors.Translate(pg.SqlState, pg.ConstraintName) is { } error)
        {
            logger.LogInformation("Foreign-Key {Constraint} verletzt.", pg.ConstraintName);
            return error;
        }
        catch (DbUpdateConcurrencyException ex)
        when (ConcurrencyErrors.Translate(ex.Entries.First().Entity.GetType()) is { } error)
        {
            logger.LogInformation("Concurrency conflict detected for entity {Entity}.", ex.Entries.First().Entity.GetType().Name);
            return error;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while attempting to save changes.");
            return Error.Unexpected("Repository.UnexpectedError", "An error occurred while attempting to save changes.");
        }

        aggregates.ForEach(a => a.ClearDomainEvents());
        await dispatcher.Dispatch(domainEvents, cancellationToken);
        return Result.Success;
    }
}