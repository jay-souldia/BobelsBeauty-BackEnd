using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Appointment;

namespace BobelsBeauty.Application.Features.Appointments.Queries.GetAllAppointments;

public record GetAllAppointmentsQuery() : IQuery<IEnumerable<AppointmentDto>>;
