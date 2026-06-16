using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Appointment;

namespace BobelsBeauty.Application.Features.Appointments.Queries.GetAppointmentsByDate;

public record GetAppointmentsByDateQuery(DateOnly Date) : IQuery<IEnumerable<AppointmentDto>>;
