using BGame.Entities.Gamenets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets;

public class GamenetBigPosterEntityMap : IEntityTypeConfiguration<GamenetBigPoster>
{
    public void Configure(EntityTypeBuilder<GamenetBigPoster> builder)
    {
        builder.ToTable("GamenetPosters");
        builder.HasKey(_ => _.Id);
        
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_ => _.GamenetId).IsRequired();
        builder.Property(_ => _.BigPoster)
            .HasMaxLength(255)
            .IsRequired();
        
        builder.HasOne(_ => _.Gamenet)
            .WithMany(_ => _.BigPosters)
            .HasForeignKey(_ => _.GamenetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}