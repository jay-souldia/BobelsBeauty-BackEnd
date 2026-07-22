using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IServiceRepository : IGenericRepository<Service>
{
    Task<IEnumerable<Service>> GetByCategoryAsync(Guid categoryId);
    Task<IEnumerable<Service>> GetActiveServicesAsync();
    Task<Service?> GetByIdWithDetailsAsync(Guid id);
    Task<bool> ExistsWithNameAsync(string name, Guid? excludeId = null);

    /// <summary>
    /// Remplace l'ensemble des images de galerie d'un service : supprime les existantes
    /// puis insère les nouvelles (via DbSet.Add pour garantir l'état « Added »).
    /// Persiste également les modifications scalaires du service s'il est déjà suivi
    /// dans le même contexte. Renvoie le service rechargé avec ses images.
    /// </summary>
    Task<Service?> ReplaceImagesAsync(Guid serviceId, IReadOnlyList<string> imageUrls);
}
