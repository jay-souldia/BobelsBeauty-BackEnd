using BobelsBeauty.Application.Common.Interfaces;
using MediatR;

namespace BobelsBeauty.Application.Features.Reviews.Commands.DeleteReview;

public class DeleteReviewHandler : IRequestHandler<DeleteReviewCommand>
{
    private readonly IReviewRepository _repository;

    public DeleteReviewHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Avis avec l'ID {request.Id} introuvable.");

        await _repository.DeleteAsync(request.Id);
    }
}
