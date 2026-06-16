using BobelsBeauty.Application.Features.Appointments.Commands.CancelAppointment;
using BobelsBeauty.Application.Features.Appointments.Commands.CompleteAppointment;
using BobelsBeauty.Application.Features.Appointments.Commands.ConfirmAppointment;
using BobelsBeauty.Application.Features.Appointments.Commands.MarkAsNoShow;
using BobelsBeauty.Application.Features.Appointments.Queries.GetAllAppointments;
using BobelsBeauty.Application.Features.Appointments.Queries.GetAppointmentsByDate;
using BobelsBeauty.Application.Features.Appointments.Queries.GetUpcomingAppointments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/appointments")]
[Authorize(Roles = "Admin")]
public class AdminAppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminAppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllAppointmentsQuery());
        return Ok(result);
    }

    [HttpGet("date/{date}")]
    public async Task<IActionResult> GetByDate(DateOnly date)
    {
        var result = await _mediator.Send(new GetAppointmentsByDateQuery(date));
        return Ok(result);
    }

    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcoming()
    {
        var result = await _mediator.Send(new GetUpcomingAppointmentsQuery());
        return Ok(result);
    }

    [HttpPut("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid id)
    {
        await _mediator.Send(new ConfirmAppointmentCommand(id));
        return NoContent();
    }

    [HttpPut("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelAppointmentRequest? request = null)
    {
        await _mediator.Send(new CancelAppointmentCommand(id, request?.CancellationReason));
        return NoContent();
    }

    [HttpPut("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id)
    {
        await _mediator.Send(new CompleteAppointmentCommand(id));
        return NoContent();
    }

    [HttpPut("{id:guid}/no-show")]
    public async Task<IActionResult> MarkAsNoShow(Guid id)
    {
        await _mediator.Send(new MarkAsNoShowCommand(id));
        return NoContent();
    }
}

public class CancelAppointmentRequest
{
    public string? CancellationReason { get; set; }
}
