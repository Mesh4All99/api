using Domain_Layer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence_Layer.Persistence.Configuration;

public class RateConf : IEntityTypeConfiguration<Rate>
{
    public void Configure(EntityTypeBuilder<Rate> builder)
    {
        builder.HasKey(k => k.RateId);

        builder.Property(k => k.RateValue).IsRequired();
        
        builder.Property(k => k.Note).IsRequired(false);

        builder.HasOne(p => p.Place)
            .WithMany(p => p.Rates);
    }
}