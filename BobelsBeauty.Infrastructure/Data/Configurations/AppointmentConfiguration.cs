using BobelsBeauty.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.AppointmentDate).IsRequired();
        builder.Property(e => e.StartTime).IsRequired();
        builder.Property(e => e.EndTime).IsRequired();
        builder.Property(e => e.Status).IsRequired();
        builder.Property(e => e.PriceAtBooking).HasColumnType("decimal(10,2)");
        builder.Property(e => e.DurationAtBooking).IsRequired();
        builder.Property(e => e.CustomerNote).HasMaxLength(500);
        builder.Property(e => e.AdminNote).HasMaxLength(500);
        builder.Property(e => e.CancellationReason).HasMaxLength(500);
        builder.Property(e => e.ConfirmationToken).HasMaxLength(500);

        builder.HasIndex(e => e.AppointmentDate);
        builder.HasIndex(e => e.ConfirmationToken);
        builder.HasIndex(e => e.Status);

        builder.HasOne(e => e.Employee)
               .WithMany()
               .HasForeignKey(e => e.EmployeeId)
               .OnDelete(DeleteBehavior.SetNull)
               .IsRequired(false);
    }
}
