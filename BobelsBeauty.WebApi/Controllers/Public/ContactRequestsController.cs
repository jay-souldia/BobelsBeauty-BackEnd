using BobelsBeauty.Application.DTOs.ContactRequest;
using BobelsBeauty.Application.Features.ContactRequests.Commands.CreateContactRequest;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

[ApiController]
[Route("api/contact-requests")]
public class ContactRequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContactRequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContactRequestDto dto)
    {
        var result = await _mediator.Send(new CreateContactRequestCommand(dto));
        return Created("", result);
    }
}
