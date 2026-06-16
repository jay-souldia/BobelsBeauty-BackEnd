using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.ServiceCategory;
using MediatR;

namespace BobelsBeauty.Application.Features.ServiceCategories.Commands.UpdateServiceCategory;

public class UpdateServiceCategoryHandler : IRequestHandler<UpdateServiceCategoryCommand, ServiceCategoryDto>
{
    private readonly IServiceCategoryRepository _repository;
    private readonly IMapper _mapper;

    public UpdateServiceCategoryHandler(IServiceCategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ServiceCategoryDto> Handle(UpdateServiceCategoryCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Catégorie de service avec l'ID {request.Id} introuvable.");

        entity.Name = request.Dto.Name;
        entity.Description = request.Dto.Description;
        entity.ImageUrl = request.Dto.ImageUrl;
        entity.DisplayOrder = request.Dto.DisplayOrder;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity);
        return _mapper.Map<ServiceCategoryDto>(entity);
    }
}
