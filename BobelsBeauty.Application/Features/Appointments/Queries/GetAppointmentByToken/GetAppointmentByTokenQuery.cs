using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Appointment;

namespace BobelsBeauty.Application.Features.Appointments.Queries.GetAppointmentByToken;

public record GetAppointmentByTokenQuery(string Token) : IQuery<AppointmentDto?>;
