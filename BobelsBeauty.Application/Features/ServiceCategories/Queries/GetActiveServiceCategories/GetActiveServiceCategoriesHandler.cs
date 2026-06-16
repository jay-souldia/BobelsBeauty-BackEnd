using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.ServiceCategory;
using MediatR;

namespace BobelsBeauty.Application.Features.ServiceCategories.Queries.GetActiveServiceCategories;

public class GetActiveServiceCategoriesHandler : IRequestHandler<GetActiveServiceCategoriesQuery, IEnumerable<ServiceCategoryDto>>
{
    private readonly IServiceCategoryRepository _repository;
    private readonly IMapper _mapper;

    public GetActiveServiceCategoriesHandler(IServiceCategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ServiceCategoryDto>> Handle(GetActiveServiceCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _repository.GetActiveWithServicesAsync();
        return _mapper.Map<IEnumerable<ServiceCategoryDto>>(categories);
    }
}
