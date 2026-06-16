using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface INotificationSettingsRepository
{
    Task<NotificationSettings?> GetAsync();
    Task UpdateAsync(NotificationSettings settings);
}
