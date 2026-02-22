using Domain_Layer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence_Layer.Persistence.Configuration;

public class AppRoleConfig(RoleManager<Role> roleManager) : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasIndex(x => x.Name).IsUnique();
        if (!roleManager.Roles.Any())
        {
            builder.HasData(
                new Role()
                {
                    Id = Guid.NewGuid().ToString(),
                    Name =  "Admin",
                    NormalizedName =  "ADMIN",
                }, new Role()
                {
                    Id = Guid.NewGuid().ToString(),
                    Name =  "Owner",
                    NormalizedName =  "OWNER",
                }, new Role()
                {
                    Id =  Guid.NewGuid().ToString(),
                    Name =  "User",
                    NormalizedName =  "USER",
                });
        }
    }
}