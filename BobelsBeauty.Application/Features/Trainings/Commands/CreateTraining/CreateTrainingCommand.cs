using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Training;
using BobelsBeauty.Domain.Entities;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.Trainings.Commands.CreateTraining;

public record CreateTrainingCommand(CreateTrainingDto Dto) : ICommand<TrainingDto>;

public class CreateTrainingHandler : IRequestHandler<CreateTrainingCommand, TrainingDto>
{
    private readonly ITrainingRepository _trainingRepository;
    private readonly IMapper _mapper;

    public CreateTrainingHandler(ITrainingRepository trainingRepository, IMapper mapper)
    {
        _trainingRepository = trainingRepository;
        _mapper = mapper;
    }

    public async Task<TrainingDto> Handle(CreateTrainingCommand request, CancellationToken cancellationToken)
    {
        var training = _mapper.Map<Training>(request.Dto);
        var created = await _trainingRepository.AddAsync(training);
        return _mapper.Map<TrainingDto>(created);
    }
}
