using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Review;

namespace BobelsBeauty.Application.Features.Reviews.Queries.GetPendingReviews;

public record GetPendingReviewsQuery() : IQuery<IEnumerable<ReviewDto>>;
