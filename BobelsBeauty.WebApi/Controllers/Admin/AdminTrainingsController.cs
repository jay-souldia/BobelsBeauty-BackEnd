using BobelsBeauty.Application.DTOs.Training;
using BobelsBeauty.Application.Features.Trainings.Commands.CreateTraining;
using BobelsBeauty.Application.Features.Trainings.Commands.DeleteTraining;
using BobelsBeauty.Application.Features.Trainings.Commands.UpdateTraining;
using BobelsBeauty.Application.Features.Trainings.Queries.GetAllTrainings;
using BobelsBeauty.Application.Features.Trainings.Queries.GetTrainingById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/trainings")]
[Authorize(Roles = "Admin")]
public class AdminTrainingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminTrainingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllTrainingsQuery(ActiveOnly: false));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetTrainingByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTrainingDto dto)
    {
        var result = await _mediator.Send(new CreateTrainingCommand(dto));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTrainingDto dto)
    {
        var result = await _mediator.Send(new UpdateTrainingCommand(id, dto));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteTrainingCommand(id));
        if (!result) return NotFound();
        return NoContent();
    }
}
