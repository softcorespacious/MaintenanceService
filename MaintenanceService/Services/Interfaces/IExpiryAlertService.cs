namespace MaintenanceService.Services.Interfaces;

using System.Threading;
using System.Threading.Tasks;

public interface IExpiryAlertService
{
    /// <summary>
    /// Checks for expiring items and sends notifications.
    /// </summary>
    Task<(int softwareAlerts, int hardwareAlerts)> CheckAndAlertAsync(CancellationToken cancellationToken = default);
}

