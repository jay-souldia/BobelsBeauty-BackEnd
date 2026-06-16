using BobelsBeauty.Domain.Common;
using BobelsBeauty.Domain.Enums;

namespace BobelsBeauty.Domain.Entities;

public class Notification : BaseEntity
{
    public string RecipientEmail { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public Guid? RelatedEntityId { get; set; }
    public bool IsSent { get; set; }
    public DateTime? SentAt { get; set; }
    public string? ErrorMessage { get; set; }
}
