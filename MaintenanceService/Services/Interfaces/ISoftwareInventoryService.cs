namespace MaintenanceService.Services.Interfaces;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MaintenanceService.DTOs.Software;
using MaintenanceService.Models;

public interface ISoftwareInventoryService
{
    /// <summary>
    /// Returns all software inventory items (optionally filtered).
    /// </summary>
    Task<List<SoftwareResponseDto>> GetAllAsync(string? labName, string? softwareName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a software inventory item by ID, or null if not found/deleted.
    /// </summary>
    Task<SoftwareResponseDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a software inventory item and returns the created representation.
    /// </summary>
    Task<SoftwareResponseDto> CreateAsync(CreateSoftwareDto dto, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a software inventory item by ID, or null if not found/deleted.
    /// </summary>
    Task<SoftwareResponseDto?> UpdateAsync(string id, UpdateSoftwareDto dto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deletes a software inventory item by ID.
    /// </summary>
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns raw software items expiring within the specified threshold.
    /// </summary>
    Task<List<SoftwareItem>> GetExpiringSoonAsync(int thresholdDays, CancellationToken cancellationToken = default);
}

