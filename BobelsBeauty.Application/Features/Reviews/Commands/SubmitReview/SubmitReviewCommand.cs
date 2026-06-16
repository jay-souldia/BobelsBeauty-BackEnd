using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Review;

namespace BobelsBeauty.Application.Features.Reviews.Commands.SubmitReview;

public record SubmitReviewCommand(CreateReviewDto Dto) : ICommand<ReviewDto>;
