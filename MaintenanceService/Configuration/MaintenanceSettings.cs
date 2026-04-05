namespace MaintenanceService.Configuration;

/// <summary>
/// Strongly-typed configuration bound from the <c>MaintenanceSettings</c> section.
/// </summary>
public sealed class MaintenanceSettings
{
    public string MongoConnectionString { get; set; } = null!;

    public string DatabaseName { get; set; } = null!;

    public string SoftwareCollectionName { get; set; } = null!;

    public string HardwareCollectionName { get; set; } = null!;

    public int ExpiryAlertThresholdDays { get; set; } = 30;

    public string NotificationWebhookUrl { get; set; } = null!;
}

