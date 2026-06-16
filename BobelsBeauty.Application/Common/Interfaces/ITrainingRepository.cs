using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface ITrainingRepository : IGenericRepository<Training>
{
    Task<IEnumerable<Training>> GetActiveAsync();
    Task<IEnumerable<Training>> GetAvailableAsync();
    Task<Training?> GetByIdWithDetailsAsync(Guid id);
    Task<bool> ExistsWithNameAsync(string name, Guid? excludeId = null);
}
