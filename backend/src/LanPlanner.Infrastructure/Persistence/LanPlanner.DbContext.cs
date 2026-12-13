namespace LanPlanner.Infrastructure.Persistence;

using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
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
        ApplyLanPartyChanges();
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

    internal void ApplyLanPartyChanges()
    {

        var affectedLanPartyIds = new HashSet<LanPartyId>();

        foreach (var entry in ChangeTracker.Entries<Participant>())
        {
            bool moderatorChanged = entry.State == EntityState.Modified && entry.Property(p => p.IsModerator).IsModified;
            bool moderatorLeft = entry.State == EntityState.Deleted && (bool)entry.Property(p => p.IsModerator).OriginalValue == true;

            if (moderatorChanged || moderatorLeft)
                affectedLanPartyIds.Add(entry.State == EntityState.Deleted
                    ? (LanPartyId)entry.Property("LanPartyId").OriginalValue
                    : (LanPartyId)entry.Property("LanPartyId").CurrentValue);
        }

        foreach (var entry in ChangeTracker.Entries<Proposal>())
        {
            bool proposalAdded = entry.State == EntityState.Added;
            bool proposalRemoved = entry.State == EntityState.Deleted;

            if (proposalAdded || proposalRemoved)
                affectedLanPartyIds.Add(entry.State == EntityState.Deleted
                    ? (LanPartyId)entry.Property("LanPartyId").OriginalValue
                    : (LanPartyId)entry.Property("LanPartyId").CurrentValue);
        }

        foreach (var entry in ChangeTracker.Entries<LanParty>())
        {
            if (entry.State == EntityState.Unchanged && affectedLanPartyIds.Contains(entry.Entity.Id))
                entry.State = EntityState.Modified;
        }
    }

}
