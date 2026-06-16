using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Reviews.Commands.ApproveReview;

public class ApproveReviewHandler : IRequestHandler<ApproveReviewCommand>
{
    private readonly IReviewRepository _repository;

    public ApproveReviewHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(ApproveReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Avis avec l'ID {request.Id} introuvable.");

        review.Status = ReviewStatus.Approved;
        review.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(review);
    }
}
