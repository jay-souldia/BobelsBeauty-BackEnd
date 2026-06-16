using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.ServiceCategory;
using BobelsBeauty.Domain.Entities;
using MediatR;

namespace BobelsBeauty.Application.Features.ServiceCategories.Commands.CreateServiceCategory;

public class CreateServiceCategoryHandler : IRequestHandler<CreateServiceCategoryCommand, ServiceCategoryDto>
{
    private readonly IServiceCategoryRepository _repository;
    private readonly IMapper _mapper;

    public CreateServiceCategoryHandler(IServiceCategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ServiceCategoryDto> Handle(CreateServiceCategoryCommand request, CancellationToken cancellationToken)
    {
        var entity = new ServiceCategory
        {
            Name = request.Dto.Name,
            Description = request.Dto.Description,
            ImageUrl = request.Dto.ImageUrl,
            DisplayOrder = request.Dto.DisplayOrder,
            IsActive = true
        };

        var created = await _repository.AddAsync(entity);
        return _mapper.Map<ServiceCategoryDto>(created);
    }
}
