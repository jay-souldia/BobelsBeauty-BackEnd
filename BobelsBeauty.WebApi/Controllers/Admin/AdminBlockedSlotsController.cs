using BobelsBeauty.Application.DTOs.BlockedSlot;
using BobelsBeauty.Application.Features.BlockedSlots.Commands.CreateBlockedSlot;
using BobelsBeauty.Application.Features.BlockedSlots.Commands.DeleteBlockedSlot;
using BobelsBeauty.Application.Features.BlockedSlots.Queries.GetBlockedSlots;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/blocked-slots")]
[Authorize(Roles = "Admin")]
public class AdminBlockedSlotsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminBlockedSlotsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] DateTime? start, [FromQuery] DateTime? end)
    {
        var result = await _mediator.Send(new GetBlockedSlotsQuery(start, end));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBlockedSlotDto dto)
    {
        var result = await _mediator.Send(new CreateBlockedSlotCommand(dto));
        return Created("", result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteBlockedSlotCommand(id));
        if (!result) return NotFound();
        return NoContent();
    }
}
