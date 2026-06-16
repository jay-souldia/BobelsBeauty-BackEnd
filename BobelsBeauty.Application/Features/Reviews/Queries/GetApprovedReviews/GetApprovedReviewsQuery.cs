using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Review;

namespace BobelsBeauty.Application.Features.Reviews.Queries.GetApprovedReviews;

public record GetApprovedReviewsQuery() : IQuery<IEnumerable<ReviewDto>>;
