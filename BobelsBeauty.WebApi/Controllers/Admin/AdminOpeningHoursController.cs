using BobelsBeauty.Application.DTOs.OpeningHour;
using BobelsBeauty.Application.Features.OpeningHours.Commands.UpdateOpeningHours;
using BobelsBeauty.Application.Features.OpeningHours.Queries.GetAllOpeningHours;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/opening-hours")]
[Authorize(Roles = "Admin")]
public class AdminOpeningHoursController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminOpeningHoursController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllOpeningHoursQuery());
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] List<UpdateOpeningHourDto> dtos)
    {
        var result = await _mediator.Send(new UpdateOpeningHoursCommand(dtos));
        return Ok(result);
    }
}
