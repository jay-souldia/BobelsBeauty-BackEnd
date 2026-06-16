using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.NotificationSettings;
using AutoMapper;
using MediatR;

namespace BobelsBeauty.Application.Features.Notifications.Queries.GetNotificationSettings;

public record GetNotificationSettingsQuery() : IQuery<NotificationSettingsDto?>;

public class GetNotificationSettingsHandler : IRequestHandler<GetNotificationSettingsQuery, NotificationSettingsDto?>
{
    private readonly INotificationSettingsRepository _notificationSettingsRepository;
    private readonly IMapper _mapper;

    public GetNotificationSettingsHandler(INotificationSettingsRepository notificationSettingsRepository, IMapper mapper)
    {
        _notificationSettingsRepository = notificationSettingsRepository;
        _mapper = mapper;
    }

    public async Task<NotificationSettingsDto?> Handle(GetNotificationSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = await _notificationSettingsRepository.GetAsync();
        return settings is null ? null : _mapper.Map<NotificationSettingsDto>(settings);
    }
}
