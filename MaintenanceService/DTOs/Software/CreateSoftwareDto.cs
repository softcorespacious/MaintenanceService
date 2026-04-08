using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MaintenanceService.Constants;
using MaintenanceService.Validation;

namespace MaintenanceService.DTOs.Software;

/// <summary>
/// Request DTO for creating a software inventory item.
/// </summary>
public sealed class CreateSoftwareDto : IValidatableObject
{
    [Required]
    public string SoftwareName { get; set; } = null!;

    // [Required]
    // [MaintenanceService.Validation.AllowedValues(new[]
    // {
    //     MaintenanceConstants.LabNames.LabA,
    //     MaintenanceConstants.LabNames.LabB,
    //     MaintenanceConstants.LabNames.LabC,
    //     MaintenanceConstants.LabNames.LabD,
    //     MaintenanceConstants.LabNames.ServerRoom,
    // })]
    public string LabName { get; set; } = null!;

    public string? Version { get; set; }

    public string? LicenseKey { get; set; }

    public DateTime InstallationDate { get; set; }

    public DateTime ExpiryDate { get; set; }

    /// <summary>
    /// Validates cross-field rules for this request.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExpiryDate <= DateTime.UtcNow)
        {
            yield return new ValidationResult(null, new[] { nameof(ExpiryDate) });
        }
    }
}

