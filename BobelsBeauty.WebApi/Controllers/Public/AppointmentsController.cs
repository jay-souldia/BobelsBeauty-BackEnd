using BobelsBeauty.Application.DTOs.Appointment;
using BobelsBeauty.Application.Features.Appointments.Commands.CancelAppointmentByToken;
using BobelsBeauty.Application.Features.Appointments.Commands.CreateAppointment;
using BobelsBeauty.Application.Features.Appointments.Queries.GetAppointmentByToken;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Crée un rendez-vous. Nécessite un compte et un paiement Stripe confirmé.
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
    {
        var result = await _mediator.Send(new CreateAppointmentCommand(dto));
        return CreatedAtAction(nameof(GetByToken), new { token = result.ConfirmationToken }, result);
    }

    [HttpGet("{token}")]
    public async Task<IActionResult> GetByToken(string token)
    {
        var result = await _mediator.Send(new GetAppointmentByTokenQuery(token));
        if (result is null) return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Annule un rendez-vous. Remboursement automatique si annulation 48h+ avant le RDV.
    /// </summary>
    [HttpDelete("{token}")]
    [Authorize]
    public async Task<IActionResult> Cancel(string token, [FromQuery] string? reason = null)
    {
        var result = await _mediator.Send(new CancelAppointmentByTokenCommand(token, reason));
        return Ok(result);
    }
}
