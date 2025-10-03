using BGame.Entities.Users.RecoveryOpportunities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Users.RecoveryOpportunities;

public class RecoveryOpportunityEntityMap : IEntityTypeConfiguration<RecoveryOpportunity>
{
    public void Configure(EntityTypeBuilder<RecoveryOpportunity> builder)
    {
        builder.ToTable("RecoveryOpportunities");
        builder.HasKey(_=>_.Id);
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_ => _.UserId).IsRequired();
        
        builder.OwnsOne(_ => _.Validity, _ =>
        {
            _.Property(_ => _.Start)
                .HasColumnName("Validity_Start")
                .IsRequired();
            _.Property(_ => _.End)
                .HasColumnName("Validity_End")
                .IsRequired();
        });

        builder.HasOne(_ => _.User)
            .WithOne(_ => _.RecoveryOpportunity)
            .HasForeignKey<RecoveryOpportunity>(_ => _.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}