using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.OpeningHour;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.OpeningHours.Commands.UpdateOpeningHours;

public record UpdateOpeningHoursCommand(List<UpdateOpeningHourDto> OpeningHours) : ICommand<List<OpeningHourDto>>;

public class UpdateOpeningHoursHandler : IRequestHandler<UpdateOpeningHoursCommand, List<OpeningHourDto>>
{
    private readonly IOpeningHourRepository _openingHourRepository;
    private readonly IMapper _mapper;

    public UpdateOpeningHoursHandler(IOpeningHourRepository openingHourRepository, IMapper mapper)
    {
        _openingHourRepository = openingHourRepository;
        _mapper = mapper;
    }

    public async Task<List<OpeningHourDto>> Handle(UpdateOpeningHoursCommand request, CancellationToken cancellationToken)
    {
        foreach (var dto in request.OpeningHours)
        {
            var openingHour = await _openingHourRepository.GetByDayOfWeekAsync(dto.DayOfWeek);
            if (openingHour is null) continue;

            openingHour.OpenTime = dto.OpenTime;
            openingHour.CloseTime = dto.CloseTime;
            openingHour.IsClosed = dto.IsClosed;
            openingHour.UpdatedAt = DateTime.UtcNow;

            await _openingHourRepository.UpdateAsync(openingHour);
        }

        var allOpeningHours = await _openingHourRepository.GetAllAsync();
        return _mapper.Map<List<OpeningHourDto>>(allOpeningHours);
    }
}
