using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Reviews.Commands.DeleteReview;

public record DeleteReviewCommand(Guid Id) : ICommand;
