using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Training;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.Trainings.Commands.UpdateTraining;

public record UpdateTrainingCommand(Guid Id, UpdateTrainingDto Dto) : ICommand<TrainingDto?>;

public class UpdateTrainingHandler : IRequestHandler<UpdateTrainingCommand, TrainingDto?>
{
    private readonly ITrainingRepository _trainingRepository;
    private readonly IMapper _mapper;

    public UpdateTrainingHandler(ITrainingRepository trainingRepository, IMapper mapper)
    {
        _trainingRepository = trainingRepository;
        _mapper = mapper;
    }

    public async Task<TrainingDto?> Handle(UpdateTrainingCommand request, CancellationToken cancellationToken)
    {
        var training = await _trainingRepository.GetByIdAsync(request.Id);
        if (training is null) return null;

        _mapper.Map(request.Dto, training);
        training.UpdatedAt = DateTime.UtcNow;

        await _trainingRepository.UpdateAsync(training);
        return _mapper.Map<TrainingDto>(training);
    }
}
