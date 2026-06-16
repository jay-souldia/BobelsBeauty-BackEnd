using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Service;
using MediatR;

namespace BobelsBeauty.Application.Features.Services.Commands.UpdateService;

public class UpdateServiceHandler : IRequestHandler<UpdateServiceCommand, ServiceDto>
{
    private readonly IServiceRepository _repository;
    private readonly IMapper _mapper;

    public UpdateServiceHandler(IServiceRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ServiceDto> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Service avec l'ID {request.Id} introuvable.");

        entity.ServiceCategoryId = request.Dto.ServiceCategoryId;
        entity.Name = request.Dto.Name;
        entity.Description = request.Dto.Description;
        entity.ImageUrl = request.Dto.ImageUrl;
        entity.Price = request.Dto.Price;
        entity.DurationMinutes = request.Dto.DurationMinutes;
        entity.DisplayOrder = request.Dto.DisplayOrder;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity);
        return _mapper.Map<ServiceDto>(entity);
    }
}
