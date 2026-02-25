using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence_Layer.Persistence.Configuration;

public class CategoryConfigurations : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.CategoryName)
            .HasMaxLength(150)
            .IsRequired();
        
        builder.HasIndex(c => c.CategoryName)
            .IsUnique();
        
        builder.HasKey(c => c.CategoryId);
        
        // Relationships
        builder.HasMany(c => c.PlaceDetails)
            .WithOne(p => p.Category)
            .IsRequired(false);
        // Relationship w subCategories.
        builder.HasMany(c => c.SubCategories)
            .WithOne(c => c.Category)
            .HasForeignKey(f => f.CategoryId)
            .IsRequired();
    }
}