using BobelsBeauty.Application.Features.GiftCards.Queries.GetAllGiftCards;
using BobelsBeauty.Application.Features.GiftCards.Queries.GetGiftCardById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

[ApiController]
[Route("api/gift-cards")]
public class GiftCardsController : ControllerBase
{
    private readonly IMediator _mediator;

    public GiftCardsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllGiftCardsQuery());
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetGiftCardByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }
}
