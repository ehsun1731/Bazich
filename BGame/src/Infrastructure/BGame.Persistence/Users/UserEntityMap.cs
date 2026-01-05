using BGame.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Users;

public class UserEntityMap : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).IsRequired().HasMaxLength(255);
        builder.Property(u => u.Username).IsRequired().HasMaxLength(255);
        builder.HasIndex(u => u.Username).IsUnique();
        builder.Property(u => u.Password).IsRequired().HasMaxLength(128);
        builder.Property(u => u.InviteCode).IsRequired().HasMaxLength(36);
        builder.Property(u => u.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(u => u.NationalCode).IsRequired(false).HasMaxLength(20);
        builder.Property(u => u.Email).IsRequired(false).HasMaxLength(255);
        builder.Property(u => u.Avatar).HasMaxLength(36).IsRequired(false);
        builder.Property(u => u.FirstName).IsRequired(false).HasMaxLength(100);
        builder.Property(u => u.LastName).IsRequired(false).HasMaxLength(100);
        builder.Property(u => u.CreatedAt).IsRequired();
        builder.Property(u => u.UpdatedAt).IsRequired(false);
        builder.Property(u => u.IsDeleted).HasDefaultValue(false).IsRequired();
        builder.Property(u => u.IsActive).HasDefaultValue(true).IsRequired();
        builder.Property(u => u.IsComplete).HasDefaultValue(false).IsRequired();
        builder.Property(u => u.IsBlocked).HasDefaultValue(false).IsRequired();
    }
}