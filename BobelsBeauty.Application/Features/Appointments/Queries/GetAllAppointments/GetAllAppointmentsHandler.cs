using AutoMapper;
using AutoMapper.QueryableExtensions;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.DTOs.Appointment;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BobelsBeauty.Application.Features.Appointments.Queries.GetAllAppointments;

public class GetAllAppointmentsHandler : IRequestHandler<GetAllAppointmentsQuery, IEnumerable<AppointmentDto>>
{
    private readonly IAppointmentRepository _repository;
    private readonly IMapper _mapper;

    public GetAllAppointmentsHandler(IAppointmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AppointmentDto>> Handle(GetAllAppointmentsQuery request, CancellationToken cancellationToken)
    {
        // Projection SQL directe vers DTO : seules les colonnes nécessaires sont lues,
        // sans charger les entités complètes ni leurs collections en mémoire.
        return await _repository.Query()
            .OrderByDescending(a => a.CreatedAt)
            .ProjectTo<AppointmentDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
