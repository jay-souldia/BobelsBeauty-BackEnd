using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Review;

namespace BobelsBeauty.Application.Features.Reviews.Queries.GetAllReviews;

public record GetAllReviewsQuery() : IQuery<IEnumerable<ReviewDto>>;
