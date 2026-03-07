using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence_Layer.Persistence.Configuration;

public class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.HasKey(k => k.PlaceId);
        
        builder.Property(p => p.PlaceName)
            .HasMaxLength(255);
        
        builder.Property(p => p.Description)
            .HasMaxLength(-1)
            .IsRequired(false);
        
        builder.Property(p=> p.Address)
            .HasMaxLength(250);
        
        builder.Property(p => p.Email)
            .HasMaxLength(250)
            .IsRequired(false);
        
        builder.HasIndex(p => p.Email)
            .IsUnique();
        
        builder.HasMany(p => p.Phones)
            .WithOne(p => p.Place)
            .HasForeignKey(d => d.PlaceId)
            .IsRequired(false);
        
        builder.HasMany(p => p.Images)
            .WithOne(p => p.Place)
            .HasForeignKey(d => d.PlaceId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasMany(r => r.Rates)
            .WithOne(r => r.Place)
            .HasForeignKey(r => r.PlaceId)
            .IsRequired();
    }
}