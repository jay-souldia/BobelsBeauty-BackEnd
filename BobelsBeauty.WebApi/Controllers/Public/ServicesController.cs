using BobelsBeauty.Application.Features.Services.Queries.GetAllServices;
using BobelsBeauty.Application.Features.Services.Queries.GetAvailableSlots;
using BobelsBeauty.Application.Features.Services.Queries.GetServiceById;
using BobelsBeauty.Application.Features.Services.Queries.GetServicesByCategory;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ServicesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllServicesQuery());
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetServiceByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpGet("{id:guid}/availability")]
    public async Task<IActionResult> GetAvailability(Guid id, [FromQuery] DateOnly date, [FromQuery] Guid? employeeId = null)
    {
        var result = await _mediator.Send(new GetAvailableSlotsQuery(id, date, employeeId));
        return Ok(result);
    }

    [HttpGet("category/{categoryId:guid}")]
    public async Task<IActionResult> GetByCategory(Guid categoryId)
    {
        var result = await _mediator.Send(new GetServicesByCategoryQuery(categoryId));
        return Ok(result);
    }
}
