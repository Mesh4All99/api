using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence_Layer.Persistence.Configuration;

public class PlaceDetailsConfigurations : IEntityTypeConfiguration<PlaceDetails>
{
    public void Configure(EntityTypeBuilder<PlaceDetails> builder)
    {
        builder.HasKey(k => k.PlaceDetailsId);
        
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
        builder.Property(p => p.Type)
            .IsRequired();
        
        builder.HasMany(p => p.Phones)
            .WithOne(p => p.PlaceDetails)
            .HasForeignKey(d => d.PlaceDetailsId)
            .IsRequired(false);
        
        builder.HasMany(p => p.Images)
            .WithOne(p => p.PlaceDetails)
            .HasForeignKey(d => d.PlaceDetailsId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        
        builder.HasOne(p => p.Place)
            .WithOne(p => p.PlaceDetails)
            .HasForeignKey<Place>(p => p.PlaceDetailsId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}