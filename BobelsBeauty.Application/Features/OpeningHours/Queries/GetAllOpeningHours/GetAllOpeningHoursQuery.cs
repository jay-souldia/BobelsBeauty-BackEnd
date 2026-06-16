using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.OpeningHour;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.OpeningHours.Queries.GetAllOpeningHours;

public record GetAllOpeningHoursQuery() : IQuery<List<OpeningHourDto>>;

public class GetAllOpeningHoursHandler : IRequestHandler<GetAllOpeningHoursQuery, List<OpeningHourDto>>
{
    private readonly IOpeningHourRepository _openingHourRepository;
    private readonly IMapper _mapper;

    public GetAllOpeningHoursHandler(IOpeningHourRepository openingHourRepository, IMapper mapper)
    {
        _openingHourRepository = openingHourRepository;
        _mapper = mapper;
    }

    public async Task<List<OpeningHourDto>> Handle(GetAllOpeningHoursQuery request, CancellationToken cancellationToken)
    {
        var openingHours = await _openingHourRepository.GetAllAsync();
        return _mapper.Map<List<OpeningHourDto>>(openingHours);
    }
}
