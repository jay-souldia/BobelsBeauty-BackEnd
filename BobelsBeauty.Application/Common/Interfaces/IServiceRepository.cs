using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IServiceRepository : IGenericRepository<Service>
{
    Task<IEnumerable<Service>> GetByCategoryAsync(Guid categoryId);
    Task<IEnumerable<Service>> GetActiveServicesAsync();
    Task<Service?> GetByIdWithDetailsAsync(Guid id);
    Task<bool> ExistsWithNameAsync(string name, Guid? excludeId = null);
}
