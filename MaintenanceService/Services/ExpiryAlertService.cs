using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using MaintenanceService.Configuration;
using MaintenanceService.Constants;
using MaintenanceService.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MaintenanceService.Services;

/// <summary>
/// Service that checks for expiring software/hardware and posts notifications to a webhook.
/// </summary>
public sealed class ExpiryAlertService : IExpiryAlertService
{
    private readonly ISoftwareInventoryService _softwareService;
    private readonly IHardwareInventoryService _hardwareService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly MaintenanceSettings _settings;
    private readonly ILogger<ExpiryAlertService> _logger;

    public ExpiryAlertService(
        ISoftwareInventoryService softwareService,
        IHardwareInventoryService hardwareService,
        IHttpClientFactory httpClientFactory,
        IOptions<MaintenanceSettings> options,
        ILogger<ExpiryAlertService> logger)
    {
        _softwareService = softwareService;
        _hardwareService = hardwareService;
        _httpClientFactory = httpClientFactory;
        _settings = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<(int softwareAlerts, int hardwareAlerts)> CheckAndAlertAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.NotificationWebhookUrl))
        {
            _logger.LogInformation(MaintenanceConstants.Logging.AlertSkippedMissingWebhook);
            return (0, 0);
        }

        var thresholdDays = _settings.ExpiryAlertThresholdDays;
        var now = DateTime.UtcNow;

        var software = await _softwareService.GetExpiringSoonAsync(thresholdDays, cancellationToken);
        var hardware = await _hardwareService.GetExpiringSoonAsync(thresholdDays, cancellationToken);

        var client = _httpClientFactory.CreateClient(MaintenanceConstants.HttpClients.NotificationClient);

        var softwareCount = 0;
        foreach (var item in software)
        {
            var daysRemaining = (int)Math.Ceiling((item.ExpiryDate - now).TotalDays);

            var payload = new ExpiryNotificationPayload
            {
                Type = MaintenanceConstants.NotificationTypes.SoftwareExpiry,
                ItemId = item.Id,
                ItemName = item.SoftwareName,
                LabName = item.LabName,
                ExpiryDate = item.ExpiryDate,
                DaysRemaining = daysRemaining,
            };

            await client.PostAsJsonAsync(_settings.NotificationWebhookUrl, payload, cancellationToken);
            _logger.LogInformation(MaintenanceConstants.Logging.AlertSent, payload.Type, payload.ItemId);
            softwareCount++;
        }

        var hardwareCount = 0;
        foreach (var item in hardware)
        {
            var daysRemaining = (int)Math.Ceiling((item.WarrantyExpiry - now).TotalDays);

            var payload = new ExpiryNotificationPayload
            {
                Type = MaintenanceConstants.NotificationTypes.HardwareWarranty,
                ItemId = item.Id,
                ItemName = item.EquipmentId,
                LabName = item.LabName,
                ExpiryDate = item.WarrantyExpiry,
                DaysRemaining = daysRemaining,
            };

            await client.PostAsJsonAsync(_settings.NotificationWebhookUrl, payload, cancellationToken);
            _logger.LogInformation(MaintenanceConstants.Logging.AlertSent, payload.Type, payload.ItemId);
            hardwareCount++;
        }

        return (softwareCount, hardwareCount);
    }

    /// <summary>
    /// Notification payload sent to <see cref="MaintenanceSettings.NotificationWebhookUrl"/>.
    /// </summary>
    private sealed class ExpiryNotificationPayload
    {
        public string Type { get; set; } = null!;
        public string? ItemId { get; set; }
        public string ItemName { get; set; } = null!;
        public string LabName { get; set; } = null!;
        public DateTime ExpiryDate { get; set; }
        public int DaysRemaining { get; set; }
    }
}

