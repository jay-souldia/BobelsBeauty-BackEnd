using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.ServiceCategory;
using MediatR;

namespace BobelsBeauty.Application.Features.ServiceCategories.Queries.GetAllServiceCategories;

public class GetAllServiceCategoriesHandler : IRequestHandler<GetAllServiceCategoriesQuery, IEnumerable<ServiceCategoryDto>>
{
    private readonly IServiceCategoryRepository _repository;
    private readonly IMapper _mapper;

    public GetAllServiceCategoriesHandler(IServiceCategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ServiceCategoryDto>> Handle(GetAllServiceCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _repository.GetAllWithServicesAsync();
        return _mapper.Map<IEnumerable<ServiceCategoryDto>>(categories);
    }
}
