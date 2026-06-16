using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.NotificationSettings;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.Notifications.Commands.UpdateNotificationSettings;

public record UpdateNotificationSettingsCommand(UpdateNotificationSettingsDto Dto) : ICommand<NotificationSettingsDto?>;

public class UpdateNotificationSettingsHandler : IRequestHandler<UpdateNotificationSettingsCommand, NotificationSettingsDto?>
{
    private readonly INotificationSettingsRepository _notificationSettingsRepository;
    private readonly IMapper _mapper;

    public UpdateNotificationSettingsHandler(INotificationSettingsRepository notificationSettingsRepository, IMapper mapper)
    {
        _notificationSettingsRepository = notificationSettingsRepository;
        _mapper = mapper;
    }

    public async Task<NotificationSettingsDto?> Handle(UpdateNotificationSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await _notificationSettingsRepository.GetAsync();
        if (settings is null) return null;

        settings.ReminderDaysBefore = request.Dto.ReminderDaysBefore;
        settings.ReminderHoursBefore = request.Dto.ReminderHoursBefore;
        settings.CancellationDeadlineHours = request.Dto.CancellationDeadlineHours;
        settings.MinBookingAdvanceHours = request.Dto.MinBookingAdvanceHours;
        settings.UpdatedAt = DateTime.UtcNow;

        await _notificationSettingsRepository.UpdateAsync(settings);
        return _mapper.Map<NotificationSettingsDto>(settings);
    }
}
