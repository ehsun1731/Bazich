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
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_=>_.Title).HasMaxLength(maxLength: 100).IsRequired();
        builder.Property(_=>_.Description).HasMaxLength(250).IsRequired(false);
    }
}