using BGame.Entities.Security.UserSessions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Security.UserSessions;

public class UserSessionEntityMap : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.ToTable("UserSessions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.UserId).HasMaxLength(255).IsRequired();
        builder.Property(x => x.DeviceId).IsRequired();
        builder.Property(x => x.AccessTokenJti).HasMaxLength(100).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.ExpiresAt).IsRequired();
        builder.Property(x => x.RevokedAt).IsRequired(false);
        builder.Property(x => x.IsRevoked).IsRequired();
        builder.Property(x => x.RevokedReason).HasMaxLength(200).IsRequired(false);
        
        builder.HasIndex(x => x.AccessTokenJti).IsUnique();
        
        builder.HasOne(x => x.Device)
            .WithMany(d => d.Sessions)
            .HasForeignKey(x => x.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}