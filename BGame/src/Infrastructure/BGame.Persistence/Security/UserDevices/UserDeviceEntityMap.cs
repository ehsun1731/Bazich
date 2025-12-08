using BGame.Entities.Security.UserDevices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Security.UserDevices;

public class UserDeviceEntityMap : IEntityTypeConfiguration<UserDevice>

{
    public void Configure(EntityTypeBuilder<UserDevice> builder)
    {
        builder.ToTable("UserDevices");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(x => x.DeviceId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.UserId).HasMaxLength(255).IsRequired();
        builder.Property(x => x.DeviceName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.OsVersion).HasMaxLength(50).IsRequired();
        builder.Property(x => x.AppVersion).HasMaxLength(20).IsRequired();
        builder.Property(x => x.FirstLoginAt).IsRequired();
        builder.Property(x => x.LastLoginAt).IsRequired();
        builder.Property(x => x.IsBlocked).HasDefaultValue(false).IsRequired();

        builder.HasIndex(x => new { x.UserId, x.DeviceId }).IsUnique();
    }
}