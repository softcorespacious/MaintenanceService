using System;
using System.ComponentModel.DataAnnotations;
using MaintenanceService.Constants;
using MaintenanceService.Validation;

namespace MaintenanceService.DTOs.Software;

/// <summary>
/// Request DTO for updating a software inventory item.
/// </summary>
public sealed class UpdateSoftwareDto
{
    public string? SoftwareName { get; set; }

    // [MaintenanceService.Validation.AllowedValues(new[]
    // {
    //     MaintenanceConstants.LabNames.LabA,
    //     MaintenanceConstants.LabNames.LabB,
    //     MaintenanceConstants.LabNames.LabC,
    //     MaintenanceConstants.LabNames.LabD,
    //     MaintenanceConstants.LabNames.ServerRoom,
    // })]
    public string? LabName { get; set; }

    public string? Version { get; set; }

    public string? LicenseKey { get; set; }

    public DateTime? InstallationDate { get; set; }

    public DateTime? ExpiryDate { get; set; }
}

