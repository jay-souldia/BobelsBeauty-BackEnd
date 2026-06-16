using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Common;

namespace BobelsBeauty.Application.Features.Services.Queries.GetAvailableSlots;

public record GetAvailableSlotsQuery(Guid ServiceId, DateOnly Date, Guid? EmployeeId = null) : IQuery<List<AvailableSlotDto>>;
