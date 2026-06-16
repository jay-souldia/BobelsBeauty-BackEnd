using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using MediatR;

namespace BobelsBeauty.Application.Features.Trainings.Commands.DeleteTraining;

public record DeleteTrainingCommand(Guid Id) : ICommand<bool>;

public class DeleteTrainingHandler : IRequestHandler<DeleteTrainingCommand, bool>
{
    private readonly ITrainingRepository _trainingRepository;

    public DeleteTrainingHandler(ITrainingRepository trainingRepository)
    {
        _trainingRepository = trainingRepository;
    }

    public async Task<bool> Handle(DeleteTrainingCommand request, CancellationToken cancellationToken)
    {
        var exists = await _trainingRepository.ExistsAsync(request.Id);
        if (!exists) return false;

        await _trainingRepository.DeleteAsync(request.Id);
        return true;
    }
}
