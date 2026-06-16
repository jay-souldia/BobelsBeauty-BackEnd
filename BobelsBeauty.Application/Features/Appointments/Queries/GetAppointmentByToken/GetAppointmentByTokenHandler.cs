using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Appointment;
using MediatR;

namespace BobelsBeauty.Application.Features.Appointments.Queries.GetAppointmentByToken;

public class GetAppointmentByTokenHandler : IRequestHandler<GetAppointmentByTokenQuery, AppointmentDto?>
{
    private readonly IAppointmentRepository _repository;
    private readonly IMapper _mapper;

    public GetAppointmentByTokenHandler(IAppointmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AppointmentDto?> Handle(GetAppointmentByTokenQuery request, CancellationToken cancellationToken)
    {
        var appointment = await _repository.GetByConfirmationTokenAsync(request.Token);
        return appointment is null ? null : _mapper.Map<AppointmentDto>(appointment);
    }
}
