using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Service;
using BobelsBeauty.Domain.Entities;
using MediatR;

namespace BobelsBeauty.Application.Features.Services.Commands.CreateService;

public class CreateServiceHandler : IRequestHandler<CreateServiceCommand, ServiceDto>
{
    private readonly IServiceRepository _repository;
    private readonly IMapper _mapper;

    public CreateServiceHandler(IServiceRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ServiceDto> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        var entity = new Service
        {
            ServiceCategoryId = request.Dto.ServiceCategoryId,
            Name = request.Dto.Name,
            Description = request.Dto.Description,
            ImageUrl = request.Dto.ImageUrl,
            Price = request.Dto.Price,
            DurationMinutes = request.Dto.DurationMinutes,
            DisplayOrder = request.Dto.DisplayOrder,
            IsActive = true
        };

        var order = 0;
        foreach (var url in request.Dto.GalleryImageUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
        {
            entity.Images.Add(new ServiceImage { ImageUrl = url, DisplayOrder = order++ });
        }

        var created = await _repository.AddAsync(entity);
        return _mapper.Map<ServiceDto>(created);
    }
}
