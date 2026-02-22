using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence_Layer.Persistence.Configuration;

public class SubCategoryConf : IEntityTypeConfiguration<SubCategories>
{
    public void Configure(EntityTypeBuilder<SubCategories> builder)
    {
        builder.HasKey(x => x.SubCategoryId);
        builder.ToTable("SubCategories");
        builder.HasIndex(x => x.Name).IsUnique();
    }
}