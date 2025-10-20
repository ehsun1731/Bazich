using BGame.Entities.Gamers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamers;

public class GamerGameEntityMap : IEntityTypeConfiguration<GamerGame>
{
    public void Configure(EntityTypeBuilder<GamerGame> builder)
    {
        builder.ToTable(name: "GamerGames");
        builder.HasKey(_ => _.Id);
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_ => _.GamerId).IsRequired();
        builder.Property(_ => _.GameId).IsRequired();

        builder.HasOne(_ => _.Gamer)
            .WithMany(_ => _.Games)
            .HasForeignKey(_ => _.GamerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}