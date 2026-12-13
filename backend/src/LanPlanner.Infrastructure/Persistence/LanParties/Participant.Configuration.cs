using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LanPlanner.Infrastructure.Persistence.LanParties;

public class ParticipantConfiguration : IEntityTypeConfiguration<Participant>
{
    public void Configure(EntityTypeBuilder<Participant> builder)
    {
        builder.ToTable("lan_party_participants");
        builder.Property<LanPartyId>("LanPartyId")
            .HasConversion(id => id.Value, value => LanPartyId.Create(value).Value);
        builder.HasKey("LanPartyId", nameof(Participant.UserId));
        builder.Property(p => p.UserId)
            .HasConversion(id => id.Value, value => UserId.Create(value).Value)
            .IsRequired();
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
