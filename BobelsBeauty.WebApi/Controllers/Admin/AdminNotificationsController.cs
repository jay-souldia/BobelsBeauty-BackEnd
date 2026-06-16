using BobelsBeauty.Application.DTOs.NotificationSettings;
using BobelsBeauty.Application.Features.Notifications.Commands.UpdateNotificationSettings;
using BobelsBeauty.Application.Features.Notifications.Queries.GetNotificationSettings;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/notifications")]
[Authorize(Roles = "Admin")]
public class AdminNotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminNotificationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("settings")]
    public async Task<IActionResult> GetSettings()
    {
        var result = await _mediator.Send(new GetNotificationSettingsQuery());
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPut("settings")]
    public async Task<IActionResult> UpdateSettings([FromBody] UpdateNotificationSettingsDto dto)
    {
        var result = await _mediator.Send(new UpdateNotificationSettingsCommand(dto));
        if (result is null) return NotFound();
        return Ok(result);
    }
}
