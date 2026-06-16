using BobelsBeauty.Application.DTOs.TrainingRequest;
using BobelsBeauty.Application.Features.TrainingRequests.Commands.UpdateTrainingRequestStatus;
using BobelsBeauty.Application.Features.TrainingRequests.Queries.GetAllTrainingRequests;
using BobelsBeauty.Application.Features.TrainingRequests.Queries.GetTrainingRequestsByTraining;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/training-requests")]
[Authorize(Roles = "Admin")]
public class AdminTrainingRequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminTrainingRequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllTrainingRequestsQuery());
        return Ok(result);
    }

    [HttpGet("training/{trainingId:guid}")]
    public async Task<IActionResult> GetByTraining(Guid trainingId)
    {
        var result = await _mediator.Send(new GetTrainingRequestsByTrainingQuery(trainingId));
        return Ok(result);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTrainingRequestStatusDto dto)
    {
        var result = await _mediator.Send(new UpdateTrainingRequestStatusCommand(id, dto));
        if (result is null) return NotFound();
        return Ok(result);
    }
}
