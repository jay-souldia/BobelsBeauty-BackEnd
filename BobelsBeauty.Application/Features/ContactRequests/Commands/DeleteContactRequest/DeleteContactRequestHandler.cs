using BobelsBeauty.Application.Common.Interfaces;
using MediatR;

namespace BobelsBeauty.Application.Features.ContactRequests.Commands.DeleteContactRequest;

public class DeleteContactRequestHandler : IRequestHandler<DeleteContactRequestCommand>
{
    private readonly IContactRequestRepository _repository;

    public DeleteContactRequestHandler(IContactRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DeleteContactRequestCommand request, CancellationToken cancellationToken)
    {
        var contactRequest = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Demande de contact avec l'ID {request.Id} introuvable.");

        await _repository.DeleteAsync(request.Id);
    }
}
