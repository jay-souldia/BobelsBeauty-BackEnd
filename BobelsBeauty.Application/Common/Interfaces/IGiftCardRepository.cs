using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IGiftCardRepository : IGenericRepository<GiftCard>
{
    Task<IEnumerable<GiftCard>> GetActiveAsync();
}
