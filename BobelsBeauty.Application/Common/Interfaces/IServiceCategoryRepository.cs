using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IServiceCategoryRepository : IGenericRepository<ServiceCategory>
{
    Task<IEnumerable<ServiceCategory>> GetAllWithServicesAsync();
    Task<ServiceCategory?> GetByIdWithServicesAsync(Guid id);
    Task<IEnumerable<ServiceCategory>> GetActiveWithServicesAsync();
    Task<bool> ExistsWithNameAsync(string name, Guid? excludeId = null);
}
