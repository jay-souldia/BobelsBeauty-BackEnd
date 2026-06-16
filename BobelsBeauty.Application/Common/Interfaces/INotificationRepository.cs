using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface INotificationRepository : IGenericRepository<Notification>
{
    Task<IEnumerable<Notification>> GetPendingAsync();
    Task<IEnumerable<Notification>> GetByEntityAsync(Guid entityId);
}
