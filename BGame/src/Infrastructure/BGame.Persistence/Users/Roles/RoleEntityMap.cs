using BGame.Entities.Users.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Users.Roles;

public class RoleEntityMap : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(50);
        
        // builder.HasData(
        //     new Role { Id = 1, Name = "Admin" },
        //     new Role { Id = 2, Name = "Gamer" },
        //     new Role { Id = 3, Name = "Gamenet" },
        //     new Role { Id = 4, Name = "Staff" }
        // );
    }
}