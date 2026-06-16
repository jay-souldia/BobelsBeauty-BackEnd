using BobelsBeauty.Application.DTOs.Service;
using BobelsBeauty.Application.Features.Services.Commands.CreateService;
using BobelsBeauty.Application.Features.Services.Commands.DeleteService;
using BobelsBeauty.Application.Features.Services.Commands.UpdateService;
using BobelsBeauty.Application.Features.Services.Queries.GetAllServices;
using BobelsBeauty.Application.Features.Services.Queries.GetServiceById;
using BobelsBeauty.Application.Features.Services.Queries.GetServicesByCategory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/services")]
[Authorize(Roles = "Admin")]
public class AdminServicesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminServicesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllServicesQuery(ActiveOnly: false));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetServiceByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpGet("category/{categoryId:guid}")]
    public async Task<IActionResult> GetByCategory(Guid categoryId)
    {
        var result = await _mediator.Send(new GetServicesByCategoryQuery(categoryId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServiceDto dto)
    {
        var result = await _mediator.Send(new CreateServiceCommand(dto));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServiceDto dto)
    {
        var result = await _mediator.Send(new UpdateServiceCommand(id, dto));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteServiceCommand(id));
        return NoContent();
    }
}
