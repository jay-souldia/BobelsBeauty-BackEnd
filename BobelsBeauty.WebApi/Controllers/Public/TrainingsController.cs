using BobelsBeauty.Application.Features.Trainings.Queries.GetAllTrainings;
using BobelsBeauty.Application.Features.Trainings.Queries.GetTrainingById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

[ApiController]
[Route("api/trainings")]
public class TrainingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TrainingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllTrainingsQuery());
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetTrainingByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }
}
