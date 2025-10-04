using BGame.Entities.Tournaments.TourPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Tournaments.TourPayments;

public class TourPaymentEntityMap : IEntityTypeConfiguration<TourPayment>
{
    public void Configure(EntityTypeBuilder<TourPayment> builder)
    {
        builder.ToTable(name: "TourPayments");
        
        builder.HasKey(keyExpression: x => x.Id);
        
        builder.Property(propertyExpression: x => x.Id).IsRequired().HasMaxLength(maxLength: 255);
        builder.Property(propertyExpression: x => x.GamerId).IsRequired();
        builder.Property(propertyExpression: x => x.GamenetId).IsRequired();
        builder.Property(propertyExpression: x => x.TournamentId).IsRequired();
        builder.Property(propertyExpression: x => x.Amount).IsRequired().HasColumnType(typeName: "decimal(19,4)");
        builder.Property(propertyExpression: x => x.Date).IsRequired();
        builder.Property(propertyExpression: x => x.Status).IsRequired();
    }
}