using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MaintenanceService.Models;

/// <summary>
/// MongoDB document for the <c>software_inventory</c> collection.
/// </summary>
public sealed class SoftwareItem
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string SoftwareName { get; set; } = null!;

    public string LabName { get; set; } = null!;

    public string? Version { get; set; }

    public string? LicenseKey { get; set; }

    public DateTime InstallationDate { get; set; }

    public DateTime ExpiryDate { get; set; }

    /// <summary>
    /// User ID associated with this record (used for filtering when names are duplicated).
    /// </summary>
    public string UserId { get; set; } = null!;

    public string InstalledBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; } = false;
}

