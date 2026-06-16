using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Tests.Helpers;

/// <summary>
/// Fabrique des entités Appointment pour les tests — évite la duplication dans chaque classe de test.
/// </summary>
public static class AppointmentFactory
{
    public static Appointment CreateConfirmed(
        Guid? id = null,
        decimal amountPaid = 30m,
        string paymentIntentId = "pi_test_123",
        DateOnly? date = null,
        TimeOnly? startTime = null)
    {
        var appointmentDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10));
        var start = startTime ?? new TimeOnly(10, 0);

        return new Appointment
        {
            Id                = id ?? Guid.NewGuid(),
            Status            = AppointmentStatus.Confirmed,
            PaymentStatus     = PaymentStatus.Paid,
            AmountPaid        = amountPaid,
            PaymentIntentId   = paymentIntentId,
            AppointmentDate   = appointmentDate,
            StartTime         = start,
            EndTime           = start.AddMinutes(60),
            PriceAtBooking    = 100m,
            ConfirmationToken = Guid.NewGuid().ToString("N"),
            ServiceId         = Guid.NewGuid(),
            CustomerId        = Guid.NewGuid()
        };
    }

    public static Appointment CreateCancelled(Guid? id = null)
    {
        var a = CreateConfirmed(id);
        a.Status = AppointmentStatus.Cancelled;
        return a;
    }

    public static Appointment CreateCompleted(Guid? id = null)
    {
        var a = CreateConfirmed(id);
        a.Status = AppointmentStatus.Completed;
        return a;
    }
}
