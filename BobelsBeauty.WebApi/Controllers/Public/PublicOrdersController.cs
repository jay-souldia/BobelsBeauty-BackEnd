using BobelsBeauty.Application.DTOs.Order;
using BobelsBeauty.Application.Features.Orders.Commands.CreateOrder;
using BobelsBeauty.Application.Features.Orders.Queries.GetOrderById;
using BobelsBeauty.Application.Features.Orders.Queries.GetOrdersByCustomer;
using BobelsBeauty.Application.Features.Orders.Queries.GetOrderById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

/// <summary>
/// Endpoints commandes accessibles aux clients authentifiés.
/// Le CustomerId est toujours extrait du JWT — jamais du body.
/// </summary>
[ApiController]
[Route("api/orders")]
[Authorize]
public class PublicOrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public PublicOrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Crée une commande après confirmation du paiement Stripe.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        var result = await _mediator.Send(new CreateOrderCommand(dto));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Retourne les commandes du client connecté.</summary>
    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        var result = await _mediator.Send(new GetMyOrdersQuery());
        return Ok(result);
    }

    /// <summary>Retourne une commande par son ID (le client ne peut voir que les siennes).</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }
}
