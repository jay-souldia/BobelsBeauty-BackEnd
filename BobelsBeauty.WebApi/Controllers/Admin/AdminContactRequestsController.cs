using BobelsBeauty.Application.Features.ContactRequests.Commands.DeleteContactRequest;
using BobelsBeauty.Application.Features.ContactRequests.Commands.MarkContactRequestAsRead;
using BobelsBeauty.Application.Features.ContactRequests.Queries.GetAllContactRequests;
using BobelsBeauty.Application.Features.ContactRequests.Queries.GetUnreadContactRequests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/contact-requests")]
[Authorize(Roles = "Admin")]
public class AdminContactRequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminContactRequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllContactRequestsQuery());
        return Ok(result);
    }

    [HttpGet("unread")]
    public async Task<IActionResult> GetUnread()
    {
        var result = await _mediator.Send(new GetUnreadContactRequestsQuery());
        return Ok(result);
    }

    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        var result = await _mediator.Send(new MarkContactRequestAsReadCommand(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteContactRequestCommand(id));
        return NoContent();
    }
}
