using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence_Layer.Persistence.Configuration;

public class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.HasKey(k => k.PlaceId);
        // placeDetails Relationship
        builder.HasOne(p => p.PlaceDetails)
            .WithOne(p => p.Place)
            .HasForeignKey<Place>(p => p.PlaceId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasMany(r => r.Rates)
            .WithOne()
            .HasForeignKey(r => r.PlaceId)
            .IsRequired();
    }
}