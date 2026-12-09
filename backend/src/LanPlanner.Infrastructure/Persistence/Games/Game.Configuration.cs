using LanPlanner.Domain.Games;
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

        builder.Ignore(g => g.Ratings);   // Mapping in S11
        builder.Ignore(g => g.Owners);    // Mapping in S11
    }
}
