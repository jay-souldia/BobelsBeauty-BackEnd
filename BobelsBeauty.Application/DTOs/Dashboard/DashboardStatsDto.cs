namespace BobelsBeauty.Application.DTOs.Dashboard;

public class DashboardStatsDto
{
    public int TodayAppointments { get; set; }
    public int WeekAppointments { get; set; }
    public decimal MonthRevenue { get; set; }
    public int NewOrders { get; set; }
    public int PendingTrainingRequests { get; set; }
    public int PendingReviews { get; set; }
}
