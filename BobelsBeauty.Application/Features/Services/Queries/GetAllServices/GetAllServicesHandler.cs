using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Service;
using MediatR;

namespace BobelsBeauty.Application.Features.Services.Queries.GetAllServices;

public class GetAllServicesHandler : IRequestHandler<GetAllServicesQuery, IEnumerable<ServiceDto>>
{
    private readonly IServiceRepository _repository;
    private readonly IMapper _mapper;

    public GetAllServicesHandler(IServiceRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ServiceDto>> Handle(GetAllServicesQuery request, CancellationToken cancellationToken)
    {
        var services = request.ActiveOnly
            ? await _repository.GetActiveServicesAsync()
            : await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<ServiceDto>>(services);
    }
}
