namespace LanPlanner.Infrastructure.Persistence;

using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
public class LanPlannerDbContext : DbContext
{
    internal DbSet<User> Users => Set<User>();

    public LanPlannerDbContext(DbContextOptions<LanPlannerDbContext> options)
        : base(options)
    {
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Game>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Property("NameNormalized").CurrentValue = entry.Entity.Name.Normalized;
        }
        return base.SaveChangesAsync(cancellationToken);
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LanPlannerDbContext).Assembly);
    }

}
