using BobelsBeauty.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobelsBeauty.Infrastructure.Data.Configurations;

public class PaymentAttemptConfiguration : IEntityTypeConfiguration<PaymentAttempt>
{
    public void Configure(EntityTypeBuilder<PaymentAttempt> builder)
    {
        builder.HasKey(e => e.Id);

        // Même longueur que Order.PaymentIntentId / Appointment.PaymentIntentId.
        builder.Property(e => e.PaymentIntentId).HasMaxLength(200);
        builder.Property(e => e.Currency).IsRequired().HasMaxLength(3);
        builder.Property(e => e.PayloadJson).IsRequired().HasColumnType("text");

        // Longueur des clés Identity.
        builder.Property(e => e.UserId).HasMaxLength(450);

        // Un PaymentIntent ne peut porter qu'une tentative. MySQL autorise plusieurs NULL
        // dans un index unique, ce qui couvre l'instant où l'ID n'est pas encore connu.
        builder.HasIndex(e => e.PaymentIntentId).IsUnique();

        // Sert la recherche des tentatives restées en attente (paiements orphelins).
        builder.HasIndex(e => new { e.Status, e.CreatedAt });
    }
}
