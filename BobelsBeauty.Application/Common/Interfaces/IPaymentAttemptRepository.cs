using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IPaymentAttemptRepository : IGenericRepository<PaymentAttempt>
{
    /// <summary>
    /// Récupère la tentative liée à un PaymentIntent. Entité suivie : l'appelant peut la
    /// modifier puis appeler UpdateAsync.
    /// </summary>
    Task<PaymentAttempt?> GetByPaymentIntentIdAsync(string paymentIntentId);

    /// <summary>
    /// Tentatives encore dans un statut donné et plus anciennes qu'un seuil.
    /// Utilisé pour repérer les paiements potentiellement encaissés sans contrepartie
    /// (statut Pending traînant depuis plus d'une heure, par exemple).
    /// </summary>
    Task<IEnumerable<PaymentAttempt>> GetStaleByStatusAsync(PaymentAttemptStatus status, DateTime olderThanUtc);
}
