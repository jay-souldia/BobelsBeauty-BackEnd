using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Dashboard;
using BobelsBeauty.Domain.Enums;
using MediatR;

namespace BobelsBeauty.Application.Features.Dashboard.Queries.GetDashboardStats;

public record GetDashboardStatsQuery() : IQuery<DashboardStatsDto>;

public class GetDashboardStatsHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly ITrainingRequestRepository _trainingRequestRepository;
    private readonly IReviewRepository _reviewRepository;

    public GetDashboardStatsHandler(
        IAppointmentRepository appointmentRepository,
        IOrderRepository orderRepository,
        ITrainingRequestRepository trainingRequestRepository,
        IReviewRepository reviewRepository)
    {
        _appointmentRepository = appointmentRepository;
        _orderRepository = orderRepository;
        _trainingRequestRepository = trainingRequestRepository;
        _reviewRepository = reviewRepository;
    }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek + (int)System.DayOfWeek.Monday);
        var weekEnd = weekStart.AddDays(7);
        var monthStart = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEnd = monthStart.AddMonths(1);

        // Today's appointments
        var todayAppointments = await _appointmentRepository.GetByDateAsync(DateOnly.FromDateTime(today));
        var todayCount = todayAppointments.Count();

        // This week's appointments
        var weekAppointments = await _appointmentRepository.GetByDateRangeAsync(weekStart, weekEnd);
        var weekCount = weekAppointments.Count();

        // Month revenue from completed orders
        var allOrders = await _orderRepository.GetAllWithDetailsAsync();
        var monthRevenue = allOrders
            .Where(o => o.CreatedAt >= monthStart && o.CreatedAt < monthEnd && o.Status != OrderStatus.Cancelled)
            .Sum(o => o.TotalAmount);

        // New/pending orders
        var newOrders = allOrders.Count(o => o.Status == OrderStatus.Pending);

        // Pending training requests
        var allTrainingRequests = await _trainingRequestRepository.GetAllWithDetailsAsync();
        var pendingTrainingRequests = allTrainingRequests.Count(tr => tr.Status == TrainingRequestStatus.Received);

        // Pending reviews
        var pendingReviews = await _reviewRepository.GetPendingAsync();
        var pendingReviewCount = pendingReviews.Count();

        return new DashboardStatsDto
        {
            TodayAppointments = todayCount,
            WeekAppointments = weekCount,
            MonthRevenue = monthRevenue,
            NewOrders = newOrders,
            PendingTrainingRequests = pendingTrainingRequests,
            PendingReviews = pendingReviewCount
        };
    }
}
