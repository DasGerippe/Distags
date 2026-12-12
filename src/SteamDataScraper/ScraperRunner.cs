using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SteamDataScraper.Creators;
using SteamDataScraper.Levels;

namespace SteamDataScraper;

/// <summary>
/// Scrapes workshop levels and their creators once and then stops the application.
/// </summary>
internal sealed class ScraperRunner : BackgroundService
{
    private readonly IServiceScopeFactory _ServiceScopeFactory;
    private readonly IHostApplicationLifetime _ApplicationLifetime;
    private readonly ILogger<ScraperRunner> _Logger;

    public ScraperRunner(
        IServiceScopeFactory serviceScopeFactory,
        IHostApplicationLifetime applicationLifetime,
        ILogger<ScraperRunner> logger)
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
                LevelScraper levelScraper = scope.ServiceProvider.GetRequiredService<LevelScraper>();
                CreatorScraper creatorScraper = scope.ServiceProvider.GetRequiredService<CreatorScraper>();

                await levelScraper.ScrapeLevelsAsync(stoppingToken).ConfigureAwait(false);
                await creatorScraper.ScrapeLevelCreatorsAsync(stoppingToken).ConfigureAwait(false);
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
}
