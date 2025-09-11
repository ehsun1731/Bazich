using BGame.Entities.Gamenets.Staffs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Staffs;

public class StaffEntityMap : IEntityTypeConfiguration<Staff>
{
    public void Configure(EntityTypeBuilder<Staff> builder)
    {
        builder.ToTable("Staffs");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.StaffRole).IsRequired();
        builder.Property(x => x.UserId).IsRequired().HasMaxLength(255);

        builder.HasOne(x => x.Gamenet)
            .WithMany(g => g.Staffs)
            .HasForeignKey(x => x.GamenetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}