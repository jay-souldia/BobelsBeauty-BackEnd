using BobelsBeauty.Application.Common;

namespace BobelsBeauty.Application.Features.Reviews.Commands.RejectReview;

public record RejectReviewCommand(Guid Id) : ICommand;
