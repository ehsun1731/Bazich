using BGame.Entities.Gamenets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets;

public class GamenetEntityMap : IEntityTypeConfiguration<Gamenet>
{
    public void Configure(EntityTypeBuilder<Gamenet> builder)
    {
        builder.ToTable(name: "Gamenets");

        builder.HasKey(keyExpression: x => x.Id);
        
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd();
        builder.Property(propertyExpression: x => x.Name).IsRequired().HasMaxLength(maxLength: 150);
        builder.Property(propertyExpression: x => x.NationalCode).IsRequired().HasMaxLength(maxLength: 15);
        builder.Property(propertyExpression: x => x.UserId).IsRequired().HasMaxLength(maxLength: 255);
        builder.Property(propertyExpression: x => x.Licence).IsRequired().HasMaxLength(maxLength: 100);
        builder.Property(propertyExpression: x => x.XP).HasDefaultValue(value: 0);
        builder.Property(propertyExpression: x => x.Rank).HasDefaultValue(value: 0);
        builder.Property(propertyExpression: x => x.Address).IsRequired().HasMaxLength(maxLength: 2000);
        builder.Property(propertyExpression: x => x.CityId).IsRequired();
        builder.Property(propertyExpression: x => x.LandLinePhone).IsRequired(required: false).HasMaxLength(maxLength: 50);
        builder.Property(propertyExpression: x => x.Avatar).IsRequired(required: false).HasMaxLength(maxLength: 255);
        builder.Property(propertyExpression: x => x.BigPoster).IsRequired(required: false).HasMaxLength(maxLength: 255);
        builder.Property(propertyExpression: x => x.Description).IsRequired(required: false).HasMaxLength(maxLength: 2000);
        builder.Property(propertyExpression: x => x.IsValid).HasDefaultValue(value: false);
        builder.Property(propertyExpression: x => x.IsDeleted).HasDefaultValue(value: false);
    }
}