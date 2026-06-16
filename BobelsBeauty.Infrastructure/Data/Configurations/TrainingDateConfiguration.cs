using BobelsBeauty.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class TrainingDateConfiguration : IEntityTypeConfiguration<TrainingDate>
{
    public void Configure(EntityTypeBuilder<TrainingDate> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.StartDate).IsRequired();
        builder.Property(e => e.EndDate).IsRequired();
        builder.Property(e => e.AvailableSpots).IsRequired();
        builder.Property(e => e.IsActive).HasDefaultValue(true);
    }
}
