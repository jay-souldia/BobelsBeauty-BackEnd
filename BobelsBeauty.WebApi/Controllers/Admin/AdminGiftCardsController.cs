using BobelsBeauty.Application.DTOs.GiftCard;
using BobelsBeauty.Application.Features.GiftCards.Commands.CreateGiftCard;
using BobelsBeauty.Application.Features.GiftCards.Commands.DeleteGiftCard;
using BobelsBeauty.Application.Features.GiftCards.Commands.UpdateGiftCard;
using BobelsBeauty.Application.Features.GiftCards.Queries.GetAllGiftCards;
using BobelsBeauty.Application.Features.GiftCards.Queries.GetGiftCardById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/gift-cards")]
[Authorize(Roles = "Admin")]
public class AdminGiftCardsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminGiftCardsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllGiftCardsQuery(ActiveOnly: false));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetGiftCardByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGiftCardDto dto)
    {
        var result = await _mediator.Send(new CreateGiftCardCommand(dto));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGiftCardDto dto)
    {
        var result = await _mediator.Send(new UpdateGiftCardCommand(id, dto));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteGiftCardCommand(id));
        if (!result) return NotFound();
        return NoContent();
    }
}
