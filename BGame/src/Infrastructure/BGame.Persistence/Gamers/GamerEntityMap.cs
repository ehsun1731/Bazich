using BGame.Entities.Gamers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamers;

public class GamerEntityMap : IEntityTypeConfiguration<Gamer>
{
    public void Configure(EntityTypeBuilder<Gamer> builder)
    {
        builder.ToTable(name: "Gamers");
        builder.HasKey(keyExpression: x => x.Id);
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd();
        builder.Property(propertyExpression: x => x.UserId).HasMaxLength(maxLength: 255).IsRequired();
        builder.Property(propertyExpression: x => x.NickName).HasMaxLength(maxLength: 150).IsRequired();
        builder.Property(propertyExpression: x => x.Rank).HasDefaultValue(value: 0).IsRequired();
        builder.Property(propertyExpression: x => x.PlatformId).IsRequired();
        builder.Property(propertyExpression: x => x.CityId).IsRequired();
        builder.Property(propertyExpression: x => x.InviteCode).HasMaxLength(maxLength: 20).IsRequired();
        builder.Property(propertyExpression: x => x.Avatar).HasMaxLength(maxLength: 255).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.IsActive).HasDefaultValue(value: false).IsRequired();
        builder.Property(propertyExpression: x => x.IsDeleted).HasDefaultValue(value: false).IsRequired();
        builder.Property(propertyExpression: x => x.Gender).IsRequired();
        builder.Property(propertyExpression: x => x.BirthDate).IsRequired();

        builder.OwnsOne(_ => _.Experience, experience =>
        {
            experience.Property(_ => _.Level)
                .HasColumnName("Experience_Level")
                .HasDefaultValue("0")
                .HasMaxLength(10)
                .IsRequired();
            experience.Property(_ => _.Xp)
                .HasColumnName("Experience_Xp")
                .HasDefaultValue(0)
                .IsRequired();
            experience.Property(_ => _.LevelId)
                .HasColumnName("Experience_LevelId")
                .IsRequired();
        });
    }
}