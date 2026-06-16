using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetByCustomerIdAsync(Guid customerId);
    Task<Order?> GetByIdWithItemsAsync(Guid id);
    Task<Order?> GetByOrderNumberAsync(string orderNumber);
    Task<IEnumerable<Order>> GetAllWithDetailsAsync();

    /// <summary>Indique si une commande utilise déjà ce PaymentIntent (protection anti-rejeu).</summary>
    Task<bool> ExistsByPaymentIntentIdAsync(string paymentIntentId);
}
