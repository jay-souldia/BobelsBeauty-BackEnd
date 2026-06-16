using BobelsBeauty.Application.DTOs.ServiceCategory;
using BobelsBeauty.Application.Features.ServiceCategories.Commands.CreateServiceCategory;
using BobelsBeauty.Application.Features.ServiceCategories.Commands.DeleteServiceCategory;
using BobelsBeauty.Application.Features.ServiceCategories.Commands.UpdateServiceCategory;
using BobelsBeauty.Application.Features.ServiceCategories.Queries.GetAllServiceCategories;
using BobelsBeauty.Application.Features.ServiceCategories.Queries.GetServiceCategoryById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/service-categories")]
[Authorize(Roles = "Admin")]
public class AdminServiceCategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminServiceCategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllServiceCategoriesQuery());
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetServiceCategoryByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServiceCategoryDto dto)
    {
        var result = await _mediator.Send(new CreateServiceCategoryCommand(dto));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServiceCategoryDto dto)
    {
        var result = await _mediator.Send(new UpdateServiceCategoryCommand(id, dto));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteServiceCategoryCommand(id));
        return NoContent();
    }
}
