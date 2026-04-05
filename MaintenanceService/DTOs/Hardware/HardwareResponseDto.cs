using System;
using MaintenanceService.Constants;
using MaintenanceService.Models;

namespace MaintenanceService.DTOs.Hardware;

/// <summary>
/// Response DTO representing a hardware inventory item.
/// </summary>
public sealed class HardwareResponseDto
{
    public string? Id { get; set; }
    public string EquipmentId { get; set; } = null!;
    public string EquipmentType { get; set; } = null!;
    public string LabName { get; set; } = null!;
    public string? Brand { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime WarrantyExpiry { get; set; }
    public string Condition { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string AddedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public string Status { get; set; } = null!;

    /// <summary>
    /// Maps a model to a response DTO with computed status.
    /// </summary>
    public static HardwareResponseDto FromModel(
        HardwareItem item,
        int expiryAlertThresholdDays,
        DateTime? utcNow = null)
    {
        var now = utcNow ?? DateTime.UtcNow;
        var status = ComputeStatus(item.WarrantyExpiry, now, expiryAlertThresholdDays);

        return new HardwareResponseDto
        {
            Id = item.Id,
            EquipmentId = item.EquipmentId,
            EquipmentType = item.EquipmentType,
            LabName = item.LabName,
            Brand = item.Brand,
            PurchaseDate = item.PurchaseDate,
            WarrantyExpiry = item.WarrantyExpiry,
            Condition = item.Condition,
            UserId = item.UserId,
            AddedBy = item.AddedBy,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            Status = status,
        };
    }

    private static string ComputeStatus(DateTime expiryDateUtc, DateTime utcNow, int thresholdDays)
    {
        if (expiryDateUtc < utcNow)
        {
            return MaintenanceConstants.Status.Expired;
        }

        if (expiryDateUtc <= utcNow.AddDays(thresholdDays))
        {
            return MaintenanceConstants.Status.ExpiringSoon;
        }

        return MaintenanceConstants.Status.Active;
    }
}

