using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.TrainingRequest;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.TrainingRequests.Commands.UpdateTrainingRequestStatus;

public record UpdateTrainingRequestStatusCommand(Guid Id, UpdateTrainingRequestStatusDto Dto) : ICommand<TrainingRequestDto?>;

public class UpdateTrainingRequestStatusHandler : IRequestHandler<UpdateTrainingRequestStatusCommand, TrainingRequestDto?>
{
    private readonly ITrainingRequestRepository _trainingRequestRepository;
    private readonly IMapper _mapper;

    public UpdateTrainingRequestStatusHandler(ITrainingRequestRepository trainingRequestRepository, IMapper mapper)
    {
        _trainingRequestRepository = trainingRequestRepository;
        _mapper = mapper;
    }

    public async Task<TrainingRequestDto?> Handle(UpdateTrainingRequestStatusCommand request, CancellationToken cancellationToken)
    {
        var trainingRequest = await _trainingRequestRepository.GetByIdAsync(request.Id);
        if (trainingRequest is null) return null;

        trainingRequest.Status = request.Dto.Status;
        trainingRequest.AdminResponse = request.Dto.AdminResponse;
        trainingRequest.UpdatedAt = DateTime.UtcNow;

        await _trainingRequestRepository.UpdateAsync(trainingRequest);
        return _mapper.Map<TrainingRequestDto>(trainingRequest);
    }
}
