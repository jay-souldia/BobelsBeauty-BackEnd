using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IContactRequestRepository : IGenericRepository<ContactRequest>
{
    Task<IEnumerable<ContactRequest>> GetUnreadAsync();
}
