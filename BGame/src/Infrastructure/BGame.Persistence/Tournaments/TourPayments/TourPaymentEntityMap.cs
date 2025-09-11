using BGame.Entities.Tournaments.TourPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Tournaments.TourPayments;

public class TourPaymentEntityMap : IEntityTypeConfiguration<TourPayment>
{
    public void Configure(EntityTypeBuilder<TourPayment> builder)
    {
        builder.ToTable("TourPayments");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).IsRequired().HasMaxLength(255);
        builder.Property(x => x.GamerId).IsRequired();
        builder.Property(x => x.GamenetId).IsRequired();
        builder.Property(x => x.TournamentId).IsRequired();
        builder.Property(x => x.Amount).IsRequired().HasColumnType("decimal(19,4)");
        builder.Property(x => x.Date).IsRequired();
        builder.Property(x => x.Status).IsRequired();
    }
}