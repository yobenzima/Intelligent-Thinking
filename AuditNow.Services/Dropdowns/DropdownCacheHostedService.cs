using AuditNow.Core.Caching;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Dropdowns;

/// <summary>
/// Hosted service that initializes the dropdown cache when the application starts
/// </summary>
public class DropdownCacheHostedService : BackgroundService
{
    #region Fields
    private readonly IServiceProvider mServiceProvider;
    private readonly ILogger<DropdownCacheHostedService> mLogger;
    private readonly TimeSpan mRefreshInterval; // Refresh every configured interval
    #endregion

    #region Ctor
    public DropdownCacheHostedService(
        IServiceProvider serviceProvider,
        ILogger<DropdownCacheHostedService> logger,
        IOptions<DropdownCacheOptions> options)
    {
        mServiceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        mLogger = logger ?? throw new ArgumentNullException(nameof(logger));

        var tMinutes = options?.Value?.RefreshIntervalMinutes ?? 60;
        if(tMinutes <= 0)
        {
            mLogger.LogWarning("Invalid RefreshIntervalMinutes ({Minutes}) in configuration; falling back to 60 tMinutes.", tMinutes);
            tMinutes = 60;
        }

        mRefreshInterval = TimeSpan.FromMinutes(tMinutes);
        mLogger.LogInformation("DropdownCacheHostedService configured to refresh every {Minutes} minute(s).", tMinutes);
    }
    #endregion

    #region BackgroundService Implementation
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            mLogger.LogInformation("Dropdown Cache Hosted Service is starting.");

            // Initial load
            await InitializeCacheAsync(stoppingToken).ConfigureAwait(false);

            // Refresh periodically
            using(var tTimer = new PeriodicTimer(mRefreshInterval))
            {
                while(await tTimer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
                {
                    mLogger.LogInformation("Refreshing dropdown cache...");
                    await InitializeCacheAsync(stoppingToken).ConfigureAwait(false);
                }
            }
        }
        catch(OperationCanceledException)
        {
            mLogger.LogInformation("Dropdown Cache Hosted Service is stopping.");
        }
        catch(Exception ex)
        {
            mLogger.LogError(ex, "An error occurred in the dropdown cache service.");
        }
    }

    private async Task InitializeCacheAsync(CancellationToken stoppingToken)
    {
        using(var tScope = mServiceProvider.CreateScope())
        {
            var tCacheService = tScope.ServiceProvider.GetRequiredService<IDropdownCacheService>();
            mLogger.LogInformation("Initializing dropdown cache service...");
            await tCacheService.InitializeCacheAsync().ConfigureAwait(false);
        }
    }
    #endregion
}
