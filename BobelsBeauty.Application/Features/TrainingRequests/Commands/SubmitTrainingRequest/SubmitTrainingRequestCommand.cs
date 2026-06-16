using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.TrainingRequest;
using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Domain.Enums;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.TrainingRequests.Commands.SubmitTrainingRequest;

public record SubmitTrainingRequestCommand(CreateTrainingRequestDto Dto) : ICommand<TrainingRequestDto>;

public class SubmitTrainingRequestHandler : IRequestHandler<SubmitTrainingRequestCommand, TrainingRequestDto>
{
    private readonly ITrainingRequestRepository _trainingRequestRepository;
    private readonly IMapper _mapper;

    public SubmitTrainingRequestHandler(ITrainingRequestRepository trainingRequestRepository, IMapper mapper)
    {
        _trainingRequestRepository = trainingRequestRepository;
        _mapper = mapper;
    }

    public async Task<TrainingRequestDto> Handle(SubmitTrainingRequestCommand request, CancellationToken cancellationToken)
    {
        var trainingRequest = _mapper.Map<TrainingRequest>(request.Dto);
        trainingRequest.Status = TrainingRequestStatus.Received;

        var created = await _trainingRequestRepository.AddAsync(trainingRequest);
        return _mapper.Map<TrainingRequestDto>(created);
    }
}
