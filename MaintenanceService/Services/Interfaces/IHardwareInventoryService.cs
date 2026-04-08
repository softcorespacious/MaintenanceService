namespace MaintenanceService.Services.Interfaces;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MaintenanceService.DTOs.Hardware;
using MaintenanceService.Models;

public interface IHardwareInventoryService
{
    /// <summary>
    /// Returns all hardware inventory items (optionally filtered).
    /// </summary>
    Task<List<HardwareResponseDto>> GetAllAsync(
        string? labName,
        string? equipmentId,
        string? condition,
        string? equipmentType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a hardware inventory item by ID, or null if not found/deleted.
    /// </summary>
    Task<HardwareResponseDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a hardware inventory item and returns the created representation.
    /// </summary>
    Task<HardwareResponseDto> CreateAsync(CreateHardwareDto dto, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a hardware inventory item by ID, or null if not found/deleted.
    /// </summary>
    Task<HardwareResponseDto?> UpdateAsync(string id, UpdateHardwareDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deletes a hardware inventory item by ID.
    /// </summary>
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates only the condition field of a hardware inventory item by ID.
    /// </summary>
    Task<HardwareResponseDto?> UpdateConditionAsync(string id, string condition, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns raw hardware items expiring within the specified threshold.
    /// </summary>
    Task<List<HardwareItem>> GetExpiringSoonAsync(int thresholdDays, CancellationToken cancellationToken = default);
}

