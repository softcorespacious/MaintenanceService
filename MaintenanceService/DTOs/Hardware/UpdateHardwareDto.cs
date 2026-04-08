using System;
using MaintenanceService.Constants;
using MaintenanceService.Validation;

namespace MaintenanceService.DTOs.Hardware;

/// <summary>
/// Request DTO for updating a hardware inventory item.
/// </summary>
public sealed class UpdateHardwareDto
{
    public string? EquipmentId { get; set; }

    [MaintenanceService.Validation.AllowedValues(new[]
    {
        MaintenanceConstants.EquipmentTypes.Computer,
        MaintenanceConstants.EquipmentTypes.Printer,
        MaintenanceConstants.EquipmentTypes.LCD,
        MaintenanceConstants.EquipmentTypes.AC,
        MaintenanceConstants.EquipmentTypes.DigitalBoard,
    })]
    public string? EquipmentType { get; set; }

    // [MaintenanceService.Validation.AllowedValues(new[]
    // {
    //     MaintenanceConstants.LabNames.LabA,
    //     MaintenanceConstants.LabNames.LabB,
    //     MaintenanceConstants.LabNames.LabC,
    //     MaintenanceConstants.LabNames.LabD,
    //     MaintenanceConstants.LabNames.ServerRoom,
    // })]
    public string? LabName { get; set; }

    public string? Brand { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public DateTime? WarrantyExpiry { get; set; }

    [MaintenanceService.Validation.AllowedValues(new[]
    {
        MaintenanceConstants.Condition.Good,
        MaintenanceConstants.Condition.NeedsRepair,
        MaintenanceConstants.Condition.Decommissioned,
    })]
    public string? Condition { get; set; }
}

