using BGame.Entities.Games.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Games.Categories;

public class CategoryEntityMap: IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable(name: "Categories");
        builder.HasKey(keyExpression: _ => _.Id);
        builder.Property(propertyExpression: _ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(propertyExpression: _=>_.Title).HasMaxLength(maxLength: 100).IsRequired();
        builder.Property(propertyExpression: _=>_.Description).HasMaxLength(maxLength: 250).IsRequired(required: false);
    }
}