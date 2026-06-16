using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Service;
using MediatR;

namespace BobelsBeauty.Application.Features.Services.Queries.GetServiceById;

public class GetServiceByIdHandler : IRequestHandler<GetServiceByIdQuery, ServiceDto?>
{
    private readonly IServiceRepository _repository;
    private readonly IMapper _mapper;

    public GetServiceByIdHandler(IServiceRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ServiceDto?> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken)
    {
        var service = await _repository.GetByIdWithDetailsAsync(request.Id);
        return service is null ? null : _mapper.Map<ServiceDto>(service);
    }
}
