using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Application.Common.Interfaces;

public interface INotificationService
{
    Task SendNotificationAsync(string recipientEmail, NotificationType type, string subject, string body, Guid? relatedEntityId = null, CancellationToken cancellationToken = default);
}
