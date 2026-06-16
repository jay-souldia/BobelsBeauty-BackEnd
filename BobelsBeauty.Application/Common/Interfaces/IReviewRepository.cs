using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface IReviewRepository : IGenericRepository<Review>
{
    Task<IEnumerable<Review>> GetByEntityAsync(ReviewEntityType entityType, Guid entityId);
    Task<IEnumerable<Review>> GetApprovedAsync();
    Task<IEnumerable<Review>> GetPendingAsync();
    Task<double> GetAverageRatingAsync(ReviewEntityType entityType, Guid entityId);
    Task<int> GetReviewCountAsync(ReviewEntityType entityType, Guid entityId);
}
