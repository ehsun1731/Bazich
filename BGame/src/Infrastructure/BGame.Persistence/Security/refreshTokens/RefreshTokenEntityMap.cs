using BGame.Entities.Security.RefreshTokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Security.refreshTokens;

public class RefreshTokenEntityMap : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(x => x.UserId).HasMaxLength(255).IsRequired();
        builder.Property(x => x.TokenHashed).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CreatedByIp).HasMaxLength(50).IsRequired();
        builder.Property(x => x.ExpiresAt).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.RevokedAt).IsRequired(false);
        builder.Property(x => x.RevokedByIp).HasMaxLength(50).IsRequired(false);
        builder.Property(x => x.RevokedReason).HasMaxLength(200).IsRequired(false);
        builder.Property(x => x.DeviceId).IsRequired();
        
        builder.HasIndex(x => x.TokenHashed).IsUnique();
        
        builder.HasOne(x => x.Device)
            .WithMany(d => d.RefreshTokens)
            .HasForeignKey(x => x.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}