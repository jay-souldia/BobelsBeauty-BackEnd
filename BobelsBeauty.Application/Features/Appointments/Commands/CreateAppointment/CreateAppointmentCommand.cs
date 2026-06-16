using BobelsBeauty.Application.Common;
using BobelsBeauty.Application.DTOs.Appointment;

namespace BobelsBeauty.Application.Features.Appointments.Commands.CreateAppointment;

public record CreateAppointmentCommand(CreateAppointmentDto Dto) : ICommand<AppointmentDto>;
