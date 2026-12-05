using ErrorOr;
using LanPlanner.Domain.SharedKernel;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using LanPlanner.Infrastructure.Persistence.Errors;

namespace LanPlanner.Infrastructure.Persistence;

internal sealed class EfUnitOfWork(ILogger<EfUnitOfWork> logger, LanPlannerDbContext dbContext) : IUnitOfWork
{
    public async Task<ErrorOr<Success>> SaveChanges(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success;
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
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while attempting to save changes.");
            return Error.Unexpected("Repository.UnexpectedError", "An error occurred while attempting to save changes.");
        }
    }
}
