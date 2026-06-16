using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IProductCategoryRepository : IGenericRepository<ProductCategory>
{
    Task<IEnumerable<ProductCategory>> GetActiveAsync();
}
