using BobelsBeauty.Domain.Common;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Domain.Entities;

public class Appointment : BaseEntity
{
    public Guid ServiceId { get; set; }
    public Guid CustomerId { get; set; }
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public decimal PriceAtBooking { get; set; }
    public int DurationAtBooking { get; set; }
    public string? CustomerNote { get; set; }
    public string? AdminNote { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime? ReminderSentAt { get; set; }
    public string ConfirmationToken { get; set; } = Guid.NewGuid().ToString("N");

    // ── Paiement ───────────────────────────────────────────────────────────────
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public PaymentType   PaymentType   { get; set; } = PaymentType.Deposit;
    /// <summary>Montant effectivement encaissé (acompte ou total).</summary>
    public decimal AmountPaid { get; set; }
    public string? PaymentIntentId { get; set; }

    public Guid? EmployeeId { get; set; }

    public Service Service { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public Employee? Employee { get; set; }
}
