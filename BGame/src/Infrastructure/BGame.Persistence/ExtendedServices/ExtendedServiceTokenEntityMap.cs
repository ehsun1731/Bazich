using BGame.Entities.ExtendedServiceTokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.ExtendedServices;

public class ExtendedServiceTokenEntityMap : IEntityTypeConfiguration<ExtendedServiceToken>
{
    public void Configure(EntityTypeBuilder<ExtendedServiceToken> builder)
    {
        builder.ToTable("ExtendedServiceTokens");
        builder.HasKey(_=>_.Id);
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_=>_.ServiceName).HasMaxLength(100).IsRequired();
        builder.Property(_=>_.AccessToken).HasMaxLength(4000).IsRequired();
        builder.Property(_=>_.RefreshToken).HasMaxLength(4000).IsRequired(false);
        builder.Property(_=>_.TokenType).HasMaxLength(50).IsRequired(false);
        builder.Property(_=>_.Scope).HasMaxLength(255).IsRequired(false);
        builder.Property(_=>_.CreatedAt).IsRequired();
        builder.Property(_=>_.UpdatedAt).IsRequired(false);
        builder.Property(_=>_.ExpiresAt).IsRequired(false);
    }
}