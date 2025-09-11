using BGame.Entities.Consts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Consts;

public class ConstXPEntityMap : IEntityTypeConfiguration<ConstXP>
{
    public void Configure(EntityTypeBuilder<ConstXP> builder)
    {
        builder.ToTable("ConstXPs");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd().HasDefaultValue(1);
        builder.Property(x => x.TourRegister).HasDefaultValue(0);
        builder.Property(x => x.CompleteProfile).HasDefaultValue(0);
        builder.Property(x => x.CreateTour).HasDefaultValue(0);
        builder.Property(x => x.FirstPlace).HasDefaultValue(0);
        builder.Property(x => x.SecondPlace).HasDefaultValue(0);
        builder.Property(x => x.ThirdPlace).HasDefaultValue(0);
        
        // builder.HasData(new ConstXP
        // {
        //     Id = 1,
        //     TourRegister = 10,
        //     CompleteProfile = 20,
        //     CreateTour = 30,
        //     FirstPlace = 100,
        //     SecondPlace = 50,
        //     ThirdPlace = 25
        // });
    }
}