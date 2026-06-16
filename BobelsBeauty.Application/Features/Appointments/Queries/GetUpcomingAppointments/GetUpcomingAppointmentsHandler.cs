using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Appointment;
using MediatR;

namespace BobelsBeauty.Application.Features.Appointments.Queries.GetUpcomingAppointments;

public class GetUpcomingAppointmentsHandler : IRequestHandler<GetUpcomingAppointmentsQuery, IEnumerable<AppointmentDto>>
{
    private readonly IAppointmentRepository _repository;
    private readonly IMapper _mapper;

    public GetUpcomingAppointmentsHandler(IAppointmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AppointmentDto>> Handle(GetUpcomingAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var appointments = await _repository.GetUpcomingAsync();
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }
}
