using BobelsBeauty.Application.Features.Reviews.Commands.ApproveReview;
using BobelsBeauty.Application.Features.Reviews.Commands.DeleteReview;
using BobelsBeauty.Application.Features.Reviews.Commands.RejectReview;
using BobelsBeauty.Application.Features.Reviews.Queries.GetAllReviews;
using BobelsBeauty.Application.Features.Reviews.Queries.GetPendingReviews;
using BobelsBeauty.Application.Features.Reviews.Queries.GetReviewsByEntity;
using BobelsBeauty.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/reviews")]
[Authorize(Roles = "Admin")]
public class AdminReviewsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminReviewsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllReviewsQuery());
        return Ok(result);
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var result = await _mediator.Send(new GetPendingReviewsQuery());
        return Ok(result);
    }

    [HttpGet("entity/{entityType}/{entityId:guid}")]
    public async Task<IActionResult> GetByEntity(ReviewEntityType entityType, Guid entityId)
    {
        var result = await _mediator.Send(new GetReviewsByEntityQuery(entityType, entityId));
        return Ok(result);
    }

    [HttpPut("{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id)
    {
        await _mediator.Send(new ApproveReviewCommand(id));
        return NoContent();
    }

    [HttpPut("{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id)
    {
        await _mediator.Send(new RejectReviewCommand(id));
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteReviewCommand(id));
        return NoContent();
    }
}
