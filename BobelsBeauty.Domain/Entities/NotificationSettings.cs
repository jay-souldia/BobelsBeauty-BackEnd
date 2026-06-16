using BobelsBeauty.Domain.Common;

namespace BobelsBeauty.Domain.Entities;

public class NotificationSettings : BaseIntEntity
{
    public int ReminderDaysBefore { get; set; } = 1;
    public int ReminderHoursBefore { get; set; } = 2;
    public int CancellationDeadlineHours { get; set; } = 24;
    public int MinBookingAdvanceHours { get; set; } = 2;
}
