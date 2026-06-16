using BobelsBeauty.Application.DTOs.Payment;
using BobelsBeauty.Application.Features.Payments.Commands.CreateAppointmentPaymentIntent;
using BobelsBeauty.Application.Features.Payments.Commands.CreateOrderPaymentIntent;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Crée un PaymentIntent Stripe pour une commande boutique.
    /// Le montant est recalculé côté serveur à partir des produits — aucun montant client.
    /// </summary>
    [HttpPost("order-intent")]
    public async Task<IActionResult> CreateOrderIntent([FromBody] CreateOrderIntentDto dto)
    {
        var result = await _mediator.Send(new CreateOrderPaymentIntentCommand(dto));
        return Ok(result);
    }

    /// <summary>
    /// Crée un PaymentIntent Stripe pour une ou plusieurs réservations.
    /// Le montant (acompte ou total) est recalculé côté serveur.
    /// </summary>
    [HttpPost("appointment-intent")]
    public async Task<IActionResult> CreateAppointmentIntent([FromBody] CreateAppointmentIntentDto dto)
    {
        var result = await _mediator.Send(new CreateAppointmentPaymentIntentCommand(dto));
        return Ok(result);
    }
}
