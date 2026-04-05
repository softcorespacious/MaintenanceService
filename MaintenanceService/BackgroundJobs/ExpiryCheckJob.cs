using System;
using System.Threading;
using System.Threading.Tasks;
using MaintenanceService.Constants;
using MaintenanceService.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MaintenanceService.BackgroundJobs;

/// <summary>
/// Daily background job that checks for expiring items and triggers alerts.
/// </summary>
public sealed class ExpiryCheckJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExpiryCheckJob> _logger;

    public ExpiryCheckJob(IServiceScopeFactory scopeFactory, ILogger<ExpiryCheckJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    /// <summary>
    /// Runs the scheduled expiry check loop until the service stops.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation(MaintenanceConstants.Logging.ExpiryCheckJobStarting);

                using var scope = _scopeFactory.CreateScope();
                var expiryAlertService = scope.ServiceProvider.GetRequiredService<IExpiryAlertService>();

                var (softwareAlerts, hardwareAlerts) = await expiryAlertService.CheckAndAlertAsync(stoppingToken);

                _logger.LogInformation(
                    MaintenanceConstants.Logging.ExpiryCheckJobCompleted,
                    softwareAlerts,
                    hardwareAlerts);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, MaintenanceConstants.Logging.ExpiryCheckJobError);
            }

            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}

