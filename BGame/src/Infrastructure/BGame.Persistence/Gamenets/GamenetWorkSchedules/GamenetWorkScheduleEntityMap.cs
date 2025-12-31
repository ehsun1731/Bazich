using BGame.Entities.Gamenets.GamenetWorkSchedules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets.GamenetWorkSchedules;

public class GamenetWorkScheduleEntityMap : IEntityTypeConfiguration<GamenetWorkSchedule>
{
    public void Configure(EntityTypeBuilder<GamenetWorkSchedule> builder)
    {
        builder.ToTable("GamenetWorkSchedules");
        builder.HasKey(_ => _.Id);
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_=>_.GamenetId).IsRequired();
        
        builder.HasOne(_=>_.Gamenet)
            .WithMany(_=>_.GamenetWorkSchedules)
            .HasForeignKey(_=>_.GamenetId).IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}