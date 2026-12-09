namespace LanPlanner.Infrastructure.Persistence;

using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

public class LanPlannerDbContext : DbContext
{
    internal DbSet<User> Users => Set<User>();

    public LanPlannerDbContext(DbContextOptions<LanPlannerDbContext> options)
        : base(options)
    {
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyGameChanges();
        return base.SaveChangesAsync(cancellationToken);
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LanPlannerDbContext).Assembly);
    }

    internal void ApplyGameChanges()
    {
        var affectedGameIds = ChangeTracker.Entries<GameMode>()
                    .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                    .Select(e => e.State == EntityState.Deleted
                        ? e.Property("GameId").OriginalValue
                        : e.Property("GameId").CurrentValue)
                    .ToHashSet();

        foreach (var entry in ChangeTracker.Entries<Game>())
        {
            if (entry.State == EntityState.Unchanged && affectedGameIds.Contains(entry.Entity.Id))
                entry.State = EntityState.Modified;

            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Property("NameNormalized").CurrentValue = entry.Entity.Name.Normalized;
        }
    }

}
