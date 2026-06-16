using BobelsBeauty.Application.Common.Interfaces;
using MediatR;

namespace BobelsBeauty.Application.Features.ServiceCategories.Commands.DeleteServiceCategory;

public class DeleteServiceCategoryHandler : IRequestHandler<DeleteServiceCategoryCommand>
{
    private readonly IServiceCategoryRepository _repository;

    public DeleteServiceCategoryHandler(IServiceCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DeleteServiceCategoryCommand request, CancellationToken cancellationToken)
    {
        var exists = await _repository.ExistsAsync(request.Id);
        if (!exists)
            throw new KeyNotFoundException($"Catégorie de service avec l'ID {request.Id} introuvable.");

        await _repository.DeleteAsync(request.Id);
    }
}
