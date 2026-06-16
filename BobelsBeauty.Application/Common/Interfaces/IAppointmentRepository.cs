using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IAppointmentRepository : IGenericRepository<Appointment>
{
    Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<IEnumerable<Appointment>> GetByCustomerIdAsync(Guid customerId);
    Task<IEnumerable<Appointment>> GetUpcomingAsync();
    Task<IEnumerable<Appointment>> GetAllWithDetailsAsync();
    Task<Appointment?> GetByIdWithDetailsAsync(Guid id);
    Task<Appointment?> GetByConfirmationTokenAsync(string token);
    Task<IEnumerable<Appointment>> GetByDateAsync(DateOnly date);

    /// <summary>
    /// Somme des montants déjà encaissés pour ce PaymentIntent. Un même paiement peut
    /// couvrir plusieurs rendez-vous (panier de réservation) : sert à éviter qu'un intent
    /// soit consommé au-delà du montant réellement payé.
    /// </summary>
    Task<decimal> GetTotalPaidByPaymentIntentAsync(string paymentIntentId);

    /// <summary>
    /// Rendez-vous se chevauchant pour un employé donné, sur une date et une plage horaire,
    /// hors rendez-vous annulés. Sert au contrôle anti-double-réservation.
    /// </summary>
    Task<bool> HasOverlapAsync(Guid? employeeId, DateOnly date, TimeOnly startTime, TimeOnly endTime);
}
