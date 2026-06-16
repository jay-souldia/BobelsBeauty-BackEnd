using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Appointment;

namespace BobelsBeauty.Application.Features.Appointments.Queries.GetUpcomingAppointments;

public record GetUpcomingAppointmentsQuery() : IQuery<IEnumerable<AppointmentDto>>;
