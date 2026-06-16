using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Appointment;
using MediatR;

namespace BobelsBeauty.Application.Features.Appointments.Queries.GetAppointmentsByDate;

public class GetAppointmentsByDateHandler : IRequestHandler<GetAppointmentsByDateQuery, IEnumerable<AppointmentDto>>
{
    private readonly IAppointmentRepository _repository;
    private readonly IMapper _mapper;

    public GetAppointmentsByDateHandler(IAppointmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AppointmentDto>> Handle(GetAppointmentsByDateQuery request, CancellationToken cancellationToken)
    {
        var appointments = await _repository.GetByDateAsync(request.Date);
        return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }
}
