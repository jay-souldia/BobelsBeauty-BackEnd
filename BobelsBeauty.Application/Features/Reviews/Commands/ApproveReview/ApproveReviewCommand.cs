using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Reviews.Commands.ApproveReview;

public record ApproveReviewCommand(Guid Id) : ICommand;
