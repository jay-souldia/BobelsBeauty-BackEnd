namespace BobelsBeauty.Application.DTOs.NotificationSettings;

public class NotificationSettingsDto
{
    public int Id { get; set; }
    public int ReminderDaysBefore { get; set; }
    public int ReminderHoursBefore { get; set; }
    public int CancellationDeadlineHours { get; set; }
    public int MinBookingAdvanceHours { get; set; }
}

public class UpdateNotificationSettingsDto
{
    public int ReminderDaysBefore { get; set; }
    public int ReminderHoursBefore { get; set; }
    public int CancellationDeadlineHours { get; set; }
    public int MinBookingAdvanceHours { get; set; }
}
