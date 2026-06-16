using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Service;
using MediatR;

namespace BobelsBeauty.Application.Features.Services.Queries.GetServicesByCategory;

public class GetServicesByCategoryHandler : IRequestHandler<GetServicesByCategoryQuery, IEnumerable<ServiceDto>>
{
    private readonly IServiceRepository _repository;
    private readonly IMapper _mapper;

    public GetServicesByCategoryHandler(IServiceRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ServiceDto>> Handle(GetServicesByCategoryQuery request, CancellationToken cancellationToken)
    {
        var services = await _repository.GetByCategoryAsync(request.CategoryId);
        return _mapper.Map<IEnumerable<ServiceDto>>(services);
    }
}
