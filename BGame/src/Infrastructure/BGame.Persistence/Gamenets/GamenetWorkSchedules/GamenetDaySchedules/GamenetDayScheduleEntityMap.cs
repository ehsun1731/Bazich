using BGame.Entities.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets.GamenetWorkSchedules.GamenetDaySchedules;

public class GamenetDayScheduleEntityMap : IEntityTypeConfiguration<GamenetDaySchedule>
{
    public void Configure(EntityTypeBuilder<GamenetDaySchedule> builder)
    {
        builder.ToTable(name: "GamenetDaySchedules");
        builder.HasKey(x => x.Id);
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_ => _.GamenetWorkScheduleId).IsRequired();
        builder.Property(_ => _.WeekDays).IsRequired();

        builder.OwnsOne(_ => _.DayRange, dayRange =>
        {
            dayRange.Property(_ => _.Start)
                .HasColumnName("DayRange_Start")
                .IsRequired();
            dayRange.Property(_ => _.End)
                .HasColumnName("DayRange_End")
                .IsRequired();
        });
        
        builder.HasOne(_ => _.WorkSchedule)
            .WithMany(_ => _.Days)
            .HasForeignKey(_ => _.GamenetWorkScheduleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}