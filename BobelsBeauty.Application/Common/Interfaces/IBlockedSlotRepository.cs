using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IBlockedSlotRepository : IGenericRepository<BlockedSlot>
{
    Task<IEnumerable<BlockedSlot>> GetByDateRangeAsync(DateTime start, DateTime end);
}
