using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.ServiceCategory;
using MediatR;

namespace BobelsBeauty.Application.Features.ServiceCategories.Queries.GetServiceCategoryById;

public class GetServiceCategoryByIdHandler : IRequestHandler<GetServiceCategoryByIdQuery, ServiceCategoryDto?>
{
    private readonly IServiceCategoryRepository _repository;
    private readonly IMapper _mapper;

    public GetServiceCategoryByIdHandler(IServiceCategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ServiceCategoryDto?> Handle(GetServiceCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _repository.GetByIdWithServicesAsync(request.Id);
        return category is null ? null : _mapper.Map<ServiceCategoryDto>(category);
    }
}
