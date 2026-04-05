using System;
using MaintenanceService.Constants;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceService.Controllers;

/// <summary>
/// Health check endpoint for the MaintenanceService.
/// </summary>
[ApiController]
[Route(MaintenanceConstants.Api.Routes.Health)]
public sealed class HealthController : ControllerBase
{
    /// <summary>
    /// Returns the current health status of the service.
    /// </summary>
    /// <returns>A health payload including UTC timestamp.</returns>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = MaintenanceConstants.Api.Health.Healthy,
            service = MaintenanceConstants.Api.Health.ServiceName,
            timestamp = DateTime.UtcNow,
        });
    }
}

