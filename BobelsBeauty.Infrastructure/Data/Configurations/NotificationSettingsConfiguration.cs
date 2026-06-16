using BobelsBeauty.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class NotificationSettingsConfiguration : IEntityTypeConfiguration<NotificationSettings>
{
    public void Configure(EntityTypeBuilder<NotificationSettings> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ReminderDaysBefore).HasDefaultValue(1);
        builder.Property(e => e.ReminderHoursBefore).HasDefaultValue(2);
        builder.Property(e => e.CancellationDeadlineHours).HasDefaultValue(24);
        builder.Property(e => e.MinBookingAdvanceHours).HasDefaultValue(2);
    }
}
