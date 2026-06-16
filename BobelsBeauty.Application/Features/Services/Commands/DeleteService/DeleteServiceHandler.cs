using BobelsBeauty.Application.Common.Interfaces;
using MediatR;

namespace BobelsBeauty.Application.Features.Services.Commands.DeleteService;

public class DeleteServiceHandler : IRequestHandler<DeleteServiceCommand>
{
    private readonly IServiceRepository _repository;

    public DeleteServiceHandler(IServiceRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
    {
        var exists = await _repository.ExistsAsync(request.Id);
        if (!exists)
            throw new KeyNotFoundException($"Service avec l'ID {request.Id} introuvable.");

        await _repository.DeleteAsync(request.Id);
    }
}
