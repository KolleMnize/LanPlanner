using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanPlanner.Infrastructure.Persistence.LanParties;

public class LanPartyConfiguration : IEntityTypeConfiguration<LanParty>
{
    public void Configure(EntityTypeBuilder<LanParty> builder)
    {
        builder.ToTable("lan_parties");

        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id)
            .HasConversion(id => id.Value, value => LanPartyId.Create(value).Value)
            .ValueGeneratedNever();

        builder.Property(l => l.Name)
            .HasConversion(name => name.Value, value => LanPartyName.Create(value).Value)
            .HasMaxLength(LanPartyName.MaxLength)
            .IsRequired();

        builder.Property<uint>("xmin").IsRowVersion();
        builder.Ignore(l => l.Participants);
        builder.Ignore(l => l.Moderators);
        builder.Ignore(l => l.Proposals);

        builder.HasMany<Participant>("participants")
            .WithOne()
            .HasForeignKey("LanPartyId")
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation("participants")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .AutoInclude();

        builder.OwnsMany<Proposal>("proposals", proposals =>
        {
            proposals.ToTable("lan_party_proposals");
            proposals.WithOwner().HasForeignKey("LanPartyId");
            proposals.HasKey("LanPartyId", nameof(Proposal.GameModeId));
            proposals.Property(p => p.GameModeId)
                .HasConversion(id => id.Value, value => GameModeId.Create(value).Value)
                .IsRequired();

            proposals.OwnsMany<Vote>("_votes", votes =>
            {
                votes.ToTable("lan_party_votes");
                votes.WithOwner().HasForeignKey("LanPartyId", "GameModeId");
                votes.HasKey("LanPartyId", "GameModeId", nameof(Vote.UserId));
                votes.Property(v => v.UserId)
                    .HasConversion(id => id.Value, value => UserId.Create(value).Value)
                    .IsRequired();
                votes.Property(v => v.Direction)
                    .HasConversion(direction => direction.Value, value => VoteDirection.Create(value).Value)
                    .IsRequired();
                votes.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(v => v.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
                votes.HasOne<Participant>()
                    .WithMany()
                    .HasForeignKey("LanPartyId", nameof(Vote.UserId))
                    .OnDelete(DeleteBehavior.Cascade);
            });
            proposals.Navigation("_votes")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            proposals.OwnsMany<Veto>("_vetos", vetos =>
            {
                vetos.ToTable("lan_party_vetos");
                vetos.WithOwner().HasForeignKey("LanPartyId", "GameModeId");
                vetos.HasKey("LanPartyId", "GameModeId", nameof(Veto.UserId));
                vetos.Property(v => v.UserId)
                    .HasConversion(id => id.Value, value => UserId.Create(value).Value)
                    .IsRequired();
                vetos.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(v => v.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
                vetos.HasIndex("LanPartyId", nameof(Veto.UserId))
                    .HasDatabaseName("IX_lan_party_vetos_LanPartyId_UserId")
                    .IsUnique();
                vetos.HasOne<Participant>()
                    .WithMany()
                    .HasForeignKey("LanPartyId", nameof(Veto.UserId))
                    .OnDelete(DeleteBehavior.Cascade);
            });
            proposals.Navigation("_vetos")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });
        builder.Navigation("proposals")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
