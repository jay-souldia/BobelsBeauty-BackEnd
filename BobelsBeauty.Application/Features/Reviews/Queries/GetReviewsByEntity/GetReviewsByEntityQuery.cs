using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Review;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.Features.Reviews.Queries.GetReviewsByEntity;

public record GetReviewsByEntityQuery(ReviewEntityType EntityType, Guid EntityId) : IQuery<IEnumerable<ReviewDto>>;
