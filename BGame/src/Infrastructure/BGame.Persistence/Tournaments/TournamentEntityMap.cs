using BGame.Entities.Tournaments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Tournaments;

public class TournamentEntityMap : IEntityTypeConfiguration<Tournament>
{
    public void Configure(EntityTypeBuilder<Tournament> builder)
    {
        builder.ToTable(name: "Tournaments");
        builder.HasKey(keyExpression: x => x.Id);
        
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(propertyExpression: x => x.GameId).IsRequired();
        builder.Property(propertyExpression: x => x.Capacity).IsRequired();
        builder.Property(propertyExpression: x => x.Title).IsRequired().HasMaxLength(maxLength: 150);
        builder.Property(propertyExpression: x => x.Type).IsRequired();
        builder.Property(propertyExpression: x => x.RewardXP).IsRequired();
        builder.Property(propertyExpression: x => x.CreationXP).IsRequired();
        builder.Property(propertyExpression: x => x.CreationDate).IsRequired();
        builder.Property(propertyExpression: x => x.StartDateTime).IsRequired();
        builder.Property(propertyExpression: x => x.EndDateTime).IsRequired();
        builder.Property(propertyExpression: x => x.IsActive).HasDefaultValue(value: true);
        
        builder.HasOne(navigationExpression: x => x.Gamenet)
            .WithMany(navigationExpression: g => g.Tournaments)
            .HasForeignKey(foreignKeyExpression: x => x.GamnetId)
            .OnDelete(deleteBehavior: DeleteBehavior.Restrict);
    }
}