using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.DTOs.Appointment;

public class AppointmentDto
{
    public Guid Id { get; set; }
    public Guid ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceCategoryName { get; set; } = string.Empty;
    public Guid? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerFirstName { get; set; } = string.Empty;
    public string CustomerLastName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public AppointmentStatus Status { get; set; }
    public decimal PriceAtBooking { get; set; }
    public int DurationAtBooking { get; set; }
    public string? CustomerNote { get; set; }
    public string? AdminNote { get; set; }
    public string? CancellationReason { get; set; }
    public string ConfirmationToken { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // ── Paiement ───────────────────────────────────────────────────────────────
    public PaymentStatus PaymentStatus    { get; set; }
    public PaymentType   PaymentType      { get; set; }
    public decimal       AmountPaid       { get; set; }
    public decimal       DepositAmount    { get; set; } // 30% du PriceAtBooking
    public string?       PaymentIntentId  { get; set; }
}

public class CreateAppointmentDto
{
    public Guid      ServiceId    { get; set; }
    public Guid?     EmployeeId   { get; set; }
    public DateOnly  AppointmentDate { get; set; }
    public TimeOnly  StartTime    { get; set; }
    public string?   CustomerNote { get; set; }

    // ── Informations client (pré-remplies depuis le compte) ────────────────────
    public string FirstName   { get; set; } = string.Empty;
    public string LastName    { get; set; } = string.Empty;
    public string Email       { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    // ── Paiement ───────────────────────────────────────────────────────────────
    public string      PaymentIntentId { get; set; } = string.Empty;
    public PaymentType PaymentType     { get; set; } = PaymentType.Deposit;
    public decimal     AmountPaid      { get; set; }
}

public class UpdateAppointmentStatusDto
{
    public AppointmentStatus Status { get; set; }
    public string? AdminNote { get; set; }
    public string? CancellationReason { get; set; }
}
