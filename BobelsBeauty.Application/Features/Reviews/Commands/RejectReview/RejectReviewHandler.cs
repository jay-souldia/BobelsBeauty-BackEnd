using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Reviews.Commands.RejectReview;

public class RejectReviewHandler : IRequestHandler<RejectReviewCommand>
{
    private readonly IReviewRepository _repository;

    public RejectReviewHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(RejectReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Avis avec l'ID {request.Id} introuvable.");

        review.Status = ReviewStatus.Rejected;
        review.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(review);
    }
}
