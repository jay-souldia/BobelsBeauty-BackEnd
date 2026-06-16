using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(Guid id);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);

    /// <summary>
    /// IQueryable non suivi (AsNoTracking) pour le côté lecture : permet une projection
    /// SQL directe vers DTO (ProjectTo) sans charger les entités complètes en mémoire.
    /// </summary>
    IQueryable<T> Query();
}
