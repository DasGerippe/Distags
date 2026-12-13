using AutoTagging;
using AutoTagging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AutoTaggerCli;

/// <summary>
/// Runs the registered AutoTaggers once and then stops the application.
/// </summary>
internal sealed class AutoTaggerRunner : BackgroundService
{
    private readonly IServiceScopeFactory _ServiceScopeFactory;
    private readonly IHostApplicationLifetime _ApplicationLifetime;
    private readonly ILogger<AutoTaggerRunner> _Logger;

    public AutoTaggerRunner(
        IServiceScopeFactory serviceScopeFactory,
        IHostApplicationLifetime applicationLifetime,
        ILogger<AutoTaggerRunner> logger)
    {
        _ServiceScopeFactory = serviceScopeFactory;
        _ApplicationLifetime = applicationLifetime;
        _Logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _Logger.LogDebug("Starting application...");

        try
        {
            AsyncServiceScope scope = _ServiceScopeFactory.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                await RunAutoTaggersAsync(scope.ServiceProvider, stoppingToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _Logger.LogInformation("Application was cancelled.");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "An unhandled error occured during application lifetime.");
            Environment.ExitCode = 1;
        }
        finally
        {
            _Logger.LogDebug("End of application.");
            _ApplicationLifetime.StopApplication();
        }
    }

    private async Task RunAutoTaggersAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        AutoTaggerSeeder autoTaggerSeeder = serviceProvider.GetRequiredService<AutoTaggerSeeder>();
        AutoTaggerHost autoTaggerHost = serviceProvider.GetRequiredService<AutoTaggerHost>();
        IEnumerable<IAutoTagger> autoTaggers = serviceProvider.GetServices<IAutoTagger>();

        await autoTaggerSeeder.CreateOrUpdateRegisteredAutoTaggers(cancellationToken).ConfigureAwait(false);

        foreach (IAutoTagger autoTagger in autoTaggers)
        {
            try
            {
                await autoTaggerHost.ExecuteAsync(autoTagger, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                _Logger.LogError(ex, "An error occurred while running {autoTagger}.", autoTagger.Name);
            }
        }
    }
}
