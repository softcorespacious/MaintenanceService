using System;
using MaintenanceService.Constants;
using MaintenanceService.Models;

namespace MaintenanceService.DTOs.Software;

/// <summary>
/// Response DTO representing a software inventory item.
/// </summary>
public sealed class SoftwareResponseDto
{
    public string? Id { get; set; }
    public string SoftwareName { get; set; } = null!;
    public string LabName { get; set; } = null!;
    public string? Version { get; set; }

    public string? LicenseKey { get; set; }

    public DateTime InstallationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string UserId { get; set; } = null!;
    public string InstalledBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public string Status { get; set; } = null!;

    /// <summary>
    /// Maps a model to a response DTO using role-based masking.
    /// </summary>
    public static SoftwareResponseDto FromModel(
        SoftwareItem item,
        int expiryAlertThresholdDays,
        DateTime? utcNow = null)
    {
        return FromModel(
            item,
            MaintenanceConstants.Roles.Student,
            expiryAlertThresholdDays,
            utcNow);
    }

    /// <summary>
    /// Maps a model to a response DTO with computed status and role-based LicenseKey masking.
    /// </summary>
    public static SoftwareResponseDto FromModel(
        SoftwareItem item,
        string userRole,
        int expiryAlertThresholdDays,
        DateTime? utcNow = null)
    {
        var now = utcNow ?? DateTime.UtcNow;
        var status = ComputeStatus(item.ExpiryDate, now, expiryAlertThresholdDays);

        return new SoftwareResponseDto
        {
            Id = item.Id,
            SoftwareName = item.SoftwareName,
            LabName = item.LabName,
            Version = item.Version,
            LicenseKey = userRole == MaintenanceConstants.Roles.Admin
                ? item.LicenseKey
                : MaintenanceConstants.Display.MaskedSecret,
            InstallationDate = item.InstallationDate,
            ExpiryDate = item.ExpiryDate,
            UserId = item.UserId,
            InstalledBy = item.InstalledBy,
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

