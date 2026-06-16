using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Common;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Services.Queries.GetAvailableSlots;

public class GetAvailableSlotsHandler : IRequestHandler<GetAvailableSlotsQuery, List<AvailableSlotDto>>
{
    private readonly IServiceRepository _serviceRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IOpeningHourRepository _openingHourRepository;
    private readonly IBlockedSlotRepository _blockedSlotRepository;

    public GetAvailableSlotsHandler(
        IServiceRepository serviceRepository,
        IAppointmentRepository appointmentRepository,
        IOpeningHourRepository openingHourRepository,
        IBlockedSlotRepository blockedSlotRepository)
    {
        _serviceRepository = serviceRepository;
        _appointmentRepository = appointmentRepository;
        _openingHourRepository = openingHourRepository;
        _blockedSlotRepository = blockedSlotRepository;
    }

    public async Task<List<AvailableSlotDto>> Handle(GetAvailableSlotsQuery request, CancellationToken cancellationToken)
    {
        var service = await _serviceRepository.GetByIdAsync(request.ServiceId)
            ?? throw new KeyNotFoundException($"Service avec l'ID {request.ServiceId} introuvable.");

        var durationMinutes = service.DurationMinutes;

        // Get opening hours for the requested day
        var dayOfWeek = (int)request.Date.DayOfWeek;
        var openingHour = await _openingHourRepository.GetByDayOfWeekAsync(dayOfWeek);

        if (openingHour is null || openingHour.IsClosed || openingHour.OpenTime is null || openingHour.CloseTime is null)
            return new List<AvailableSlotDto>();

        var openTime = openingHour.OpenTime.Value;
        var closeTime = openingHour.CloseTime.Value;

        // Get existing appointments for this date, filtered by employee when specified
        var appointments = await _appointmentRepository.GetByDateAsync(request.Date);
        var activeAppointments = appointments
            .Where(a => a.Status != AppointmentStatus.Cancelled)
            .Where(a => !request.EmployeeId.HasValue || a.EmployeeId == request.EmployeeId)
            .ToList();

        // Get blocked slots for this date
        var dateStart = request.Date.ToDateTime(TimeOnly.MinValue);
        var dateEnd = request.Date.ToDateTime(TimeOnly.MaxValue);
        var blockedSlots = await _blockedSlotRepository.GetByDateRangeAsync(dateStart, dateEnd);

        // Generate all possible slots in 15-minute increments
        var availableSlots = new List<AvailableSlotDto>();
        var slotStart = openTime;

        while (true)
        {
            var slotEnd = slotStart.AddMinutes(durationMinutes);

            // Stop if slot would exceed closing time
            if (slotEnd > closeTime)
                break;

            // Check if slot overlaps with any existing appointment
            var overlapsAppointment = activeAppointments.Any(a =>
                slotStart < a.EndTime && slotEnd > a.StartTime);

            // Check if slot overlaps with any blocked slot
            var overlapsBlocked = blockedSlots.Any(b =>
            {
                var blockedStart = TimeOnly.FromDateTime(b.StartDateTime);
                var blockedEnd = TimeOnly.FromDateTime(b.EndDateTime);
                return slotStart < blockedEnd && slotEnd > blockedStart;
            });

            if (!overlapsAppointment && !overlapsBlocked)
            {
                availableSlots.Add(new AvailableSlotDto
                {
                    Date = request.Date,
                    StartTime = slotStart,
                    EndTime = slotEnd
                });
            }

            slotStart = slotStart.AddMinutes(15);
        }

        return availableSlots;
    }
}
