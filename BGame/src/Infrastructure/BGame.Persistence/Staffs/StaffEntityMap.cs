using BGame.Entities.Gamenets.Staffs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Staffs;

public class StaffEntityMap : IEntityTypeConfiguration<Staff>
{
    public void Configure(EntityTypeBuilder<Staff> builder)
    {
        builder.ToTable(name: "Staffs");
        
        builder.HasKey(keyExpression: x => x.Id);
        
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(propertyExpression: x => x.StaffRole).IsRequired();
        builder.Property(propertyExpression: x => x.UserId).IsRequired().HasMaxLength(maxLength: 255);

        builder.HasOne(navigationExpression: x => x.Gamenet)
            .WithMany(navigationExpression: g => g.Staffs)
            .HasForeignKey(foreignKeyExpression: x => x.GamenetId)
            .OnDelete(deleteBehavior: DeleteBehavior.Cascade);
    }
}