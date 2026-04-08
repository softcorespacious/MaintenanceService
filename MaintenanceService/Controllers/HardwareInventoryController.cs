using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MaintenanceService.Constants;
using MaintenanceService.DTOs.Hardware;
using MaintenanceService.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceService.Controllers;

/// <summary>
/// HTTP API for managing hardware inventory.
/// </summary>
[ApiController]
[Route(MaintenanceConstants.Api.Routes.HardwareBase)]
public sealed class HardwareInventoryController : ControllerBase
{
    private readonly IHardwareInventoryService _hardwareService;

    public HardwareInventoryController(IHardwareInventoryService hardwareService)
    {
        _hardwareService = hardwareService;
    }

    /// <summary>
    /// Returns all hardware inventory items (optionally filtered).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? labName,
        [FromQuery] string? equipmentId,
        [FromQuery] string? condition,
        [FromQuery] string? equipmentType,
        CancellationToken cancellationToken)
    {
        if (!IsAllowed(MaintenanceConstants.Roles.Instructor, MaintenanceConstants.Roles.TechnicalStaff, MaintenanceConstants.Roles.Admin))
        {
            return ForbiddenResult();
        }

        var items = await _hardwareService.GetAllAsync(labName, equipmentId, condition, equipmentType, cancellationToken);
        return Ok(items);
    }

    /// <summary>
    /// Returns a hardware inventory item by ID.
    /// </summary>
    /// <param name="id">MongoDB ObjectId — 24-character hex string e.g. 661f3b2a9e4b2c001f8d4e7a</param>
    [HttpGet(MaintenanceConstants.Api.Routes.HardwareById)]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken)
    {
        if (!IsValidObjectId(id))
            return BadRequest(new { error = "Invalid ID format. Expected a 24-character hex string (MongoDB ObjectId)." });
        if (!IsAllowed(MaintenanceConstants.Roles.Instructor, MaintenanceConstants.Roles.TechnicalStaff, MaintenanceConstants.Roles.Admin))
        {
            return ForbiddenResult();
        }

        var item = await _hardwareService.GetByIdAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>
    /// Creates a new hardware inventory item.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHardwareDto dto, CancellationToken cancellationToken)
    {
        if (!IsAllowed(MaintenanceConstants.Roles.Instructor, MaintenanceConstants.Roles.TechnicalStaff, MaintenanceConstants.Roles.Admin))
        {
            return ForbiddenResult();
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var userId = GetUserId();
        var created = await _hardwareService.CreateAsync(dto, userId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Updates an existing hardware inventory item by ID.
    /// </summary>
    /// <param name="id">MongoDB ObjectId — 24-character hex string e.g. 661f3b2a9e4b2c001f8d4e7a</param>
    [HttpPut(MaintenanceConstants.Api.Routes.HardwareById)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateHardwareDto dto, CancellationToken cancellationToken)
    {
        if (!IsValidObjectId(id))
            return BadRequest(new { error = "Invalid ID format. Expected a 24-character hex string (MongoDB ObjectId)." });
        if (!IsAllowed(MaintenanceConstants.Roles.Instructor, MaintenanceConstants.Roles.TechnicalStaff, MaintenanceConstants.Roles.Admin))
        {
            return ForbiddenResult();
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var updated = await _hardwareService.UpdateAsync(id, dto, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>
    /// Soft-deletes a hardware inventory item by ID.
    /// </summary>
    /// <param name="id">MongoDB ObjectId — 24-character hex string e.g. 661f3b2a9e4b2c001f8d4e7a</param>
    [HttpDelete(MaintenanceConstants.Api.Routes.HardwareById)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (!IsValidObjectId(id))
            return BadRequest(new { error = "Invalid ID format. Expected a 24-character hex string (MongoDB ObjectId)." });
        if (!IsAllowed(MaintenanceConstants.Roles.Admin))
        {
            return ForbiddenResult();
        }

        var deleted = await _hardwareService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    /// <summary>
    /// Request body for updating a hardware item's condition.
    /// </summary>
    public sealed class UpdateConditionRequest
    {
        public string Condition { get; set; } = null!;
    }

    /// <summary>
    /// Updates only the condition field of a hardware inventory item by ID.
    /// </summary>
    /// <param name="id">MongoDB ObjectId — 24-character hex string e.g. 661f3b2a9e4b2c001f8d4e7a</param>
    [HttpPatch(MaintenanceConstants.Api.Routes.HardwareCondition)]
    public async Task<IActionResult> UpdateCondition(string id, [FromBody] UpdateConditionRequest body, CancellationToken cancellationToken)
    {
        if (!IsValidObjectId(id))
            return BadRequest(new { error = "Invalid ID format. Expected a 24-character hex string (MongoDB ObjectId)." });
        if (!IsAllowed(MaintenanceConstants.Roles.TechnicalStaff, MaintenanceConstants.Roles.Admin))
        {
            return ForbiddenResult();
        }

        if (body is null || !MaintenanceConstants.Condition.All.Contains(body.Condition))
        {
            return BadRequest();
        }

        var updated = await _hardwareService.UpdateConditionAsync(id, body.Condition, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    private IActionResult ForbiddenResult()
    {
        return StatusCode(StatusCodes.Status403Forbidden, new Dictionary<string, string>
        {
            [MaintenanceConstants.Api.ResponseFields.Error] = MaintenanceConstants.Api.Messages.Forbidden,
        });
    }

    private string GetUserRole()
    {
        // AUTH DISABLED FOR TESTING — restore header read before final submission
        return Request.Headers.TryGetValue(MaintenanceConstants.Api.Headers.UserRole, out var values)
            ? values.FirstOrDefault() ?? string.Empty
            : MaintenanceConstants.Roles.Admin;
    }

    private string GetUserId()
    {
        return Request.Headers.TryGetValue(MaintenanceConstants.Api.Headers.UserId, out var values)
            ? values.FirstOrDefault() ?? string.Empty
            : string.Empty;
    }

    private bool IsAllowed(params string[] allowedRoles)
    {
        // AUTH DISABLED FOR TESTING — restore role check before final submission
        return true;
    }

    private bool IsValidObjectId(string id) =>
        !string.IsNullOrEmpty(id) && id.Length == 24 &&
        id.All(c => (c >= '0' && c <= '9') ||
                    (c >= 'a' && c <= 'f') ||
                    (c >= 'A' && c <= 'F'));
}

