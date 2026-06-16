using BobelsBeauty.Application.DTOs.TrainingRequest;
using BobelsBeauty.Application.Features.TrainingRequests.Commands.SubmitTrainingRequest;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

[ApiController]
[Route("api/training-requests")]
public class TrainingRequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TrainingRequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] CreateTrainingRequestDto dto)
    {
        var result = await _mediator.Send(new SubmitTrainingRequestCommand(dto));
        return CreatedAtAction(null, new { id = result.Id }, result);
    }
}
