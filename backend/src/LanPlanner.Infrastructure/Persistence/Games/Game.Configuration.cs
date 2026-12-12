using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanPlanner.Infrastructure.Persistence.Games;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("games");

        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id)
            .HasConversion(id => id.Value, value => GameId.Create(value).Value)
            .ValueGeneratedNever();

        builder.Property(g => g.Name)
            .HasConversion(name => name.Value, value => GameName.Create(value).Value)
            .HasMaxLength(GameName.MaxLength)
            .IsRequired();

        builder.Property<string>("NameNormalized")
            .HasMaxLength(GameName.MaxLength)
            .IsRequired();

        builder.HasIndex("NameNormalized").HasDatabaseName("IX_games_NameNormalized").IsUnique();

        builder.Property<uint>("xmin").IsRowVersion();

        builder.OwnsMany(g => g.GameModes, modes =>
        {
            modes.ToTable("game_modes");
            modes.WithOwner().HasForeignKey("GameId");
            modes.HasKey(m => m.Id);
            modes.Property(m => m.Id)
                .HasConversion(id => id.Value, value => GameModeId.Create(value).Value)
                .ValueGeneratedNever();
            modes.Property(m => m.Name)
                .HasConversion(name => name.Value, value => GameModeName.Create(value).Value)
                .HasMaxLength(GameModeName.MaxLength)
                .IsRequired();
            modes.Property(m => m.MaxPlayers)
                .HasConversion(maxPlayers => maxPlayers.Value, value => MaxPlayers.Create(value).Value)
                .IsRequired();
            modes.Property(m => m.IsDefault)
                .IsRequired();
        });
        builder.Navigation(g => g.GameModes)
            .HasField("gameModes")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(g => g.Ratings, ratings =>
        {
            ratings.ToTable("game_ratings");
            ratings.WithOwner().HasForeignKey("GameId");
            ratings.HasKey("GameId", nameof(Rating.UserId));
            ratings.Property(r => r.UserId).HasConversion(id => id.Value, value => UserId.Create(value).Value);
            ratings.Property(r => r.Stars).HasConversion(stars => stars.Value, value => Stars.Create(value).Value);
            ratings.HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        builder.Navigation(g => g.Ratings)
            .HasField("ratings")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(o => o.Owners, owners =>
        {
            owners.ToTable("game_owners");
            owners.WithOwner().HasForeignKey("GameId");
            owners.HasKey("GameId", nameof(GameOwner.UserId));
            owners.Property(o => o.UserId).HasConversion(id => id.Value, value => UserId.Create(value).Value);
            owners.HasOne<User>()
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        builder.Navigation(g => g.Owners)
            .HasField("owners")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
