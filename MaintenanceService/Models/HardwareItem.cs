using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MaintenanceService.Models;

/// <summary>
/// MongoDB document for the <c>hardware_inventory</c> collection.
/// </summary>
public sealed class HardwareItem
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string EquipmentId { get; set; } = null!;

    public string EquipmentType { get; set; } = null!;

    public string LabName { get; set; } = null!;

    public string? Brand { get; set; }

    public DateTime PurchaseDate { get; set; }

    public DateTime WarrantyExpiry { get; set; }

    public string Condition { get; set; } = null!;

    /// <summary>
    /// User ID associated with this record (used for filtering when names are duplicated).
    /// </summary>
    public string UserId { get; set; } = null!;

    public string AddedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; } = false;
}

