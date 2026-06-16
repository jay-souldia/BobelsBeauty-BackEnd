using BobelsBeauty.Application.DTOs.Review;
using BobelsBeauty.Application.Features.Reviews.Commands.SubmitReview;
using BobelsBeauty.Application.Features.Reviews.Queries.GetReviewsByEntity;
using BobelsBeauty.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReviewsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("service/{serviceId:guid}")]
    public async Task<IActionResult> GetByService(Guid serviceId)
    {
        var result = await _mediator.Send(new GetReviewsByEntityQuery(ReviewEntityType.Service, serviceId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] CreateReviewDto dto)
    {
        var result = await _mediator.Send(new SubmitReviewCommand(dto));
        return CreatedAtAction(null, new { id = result.Id }, result);
    }
}
