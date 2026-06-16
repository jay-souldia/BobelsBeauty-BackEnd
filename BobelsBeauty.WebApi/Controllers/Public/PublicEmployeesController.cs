using BobelsBeauty.Application.Features.Employees.Queries.GetAllEmployees;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

/// <summary>
/// Endpoint public : retourne uniquement les employés actifs pour le booking côté client.
/// Pas d'authentification requise.
/// </summary>
[ApiController]
[Route("api/employees")]
public class PublicEmployeesController : ControllerBase
{
    private readonly IMediator _mediator;

    public PublicEmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetActive()
    {
        var result = await _mediator.Send(new GetAllEmployeesQuery(ActiveOnly: true));
        return Ok(result);
    }
}
