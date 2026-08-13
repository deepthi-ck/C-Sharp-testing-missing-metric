using CSharpTesting.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSharpTesting.Api.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/admin")]
public sealed class AdminController : ControllerBase
{
    private readonly NotificationService _notifications;

    public AdminController(NotificationService notifications) => _notifications = notifications;

    [HttpGet("notifications")]
    public ActionResult<object> Notifications()
    {
        return Ok(new { events = _notifications.Drain(50) });
    }
}
