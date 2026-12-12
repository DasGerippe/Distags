using AppHostUtils;
using Distags.Core;
using Distags.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;
using SerilogUtils;
using SteamDataScraper.Creators;
using SteamDataScraper.Levels;
using SteamWebApi;

namespace SteamDataScraper;

internal class Program
{
    static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .ConfigureBootstrapLogger()
            .CreateBootstrapLogger();

        try
        {
            Log.Debug("Setting up application host...");

            HostApplicationBuilder hostBuilder = Host.CreateApplicationBuilder(args);

            hostBuilder.Configuration.AddDockerSecrets();
            hostBuilder.Configuration.ReplaceConnectionStringPassword("DistagsDatabase");

            hostBuilder.Logging.ClearProviders();
            hostBuilder.Services.AddSerilog(loggerConfig => loggerConfig
                .ReadFrom.Configuration(hostBuilder.Configuration)
                .ConfigureSinks<Program>(writeToFile: hostBuilder.Environment.IsDevelopment()));

            hostBuilder.Services.AddSteamWebApi("SteamWebApi");

            hostBuilder.Services.AddOptions<CreatorRefreshSettings>()
                .BindConfiguration($"{nameof(SteamDataScraper)}:{nameof(CreatorRefreshSettings)}")
                .ValidateDataAnnotations()
                .ValidateOnStart();
            hostBuilder.Services.AddTransient<CreatorRefreshSettings>(serviceProvider =>
                serviceProvider.GetRequiredService<IOptions<CreatorRefreshSettings>>().Value);

            hostBuilder.Services.AddDistagsPersistence(hostBuilder.Configuration.GetRequiredConnectionString("DistagsDatabase"));
            hostBuilder.Services.AddDistagsCore();

            hostBuilder.Services.AddHostedService<ScraperRunner>();
            hostBuilder.Services.AddTransient<LevelScraper>();
            hostBuilder.Services.AddTransient<CreatorScraper>();
            hostBuilder.Services.AddTransient<ICreatorRefreshDateManager, CreatorRefreshDateDatabaseManager>();
            hostBuilder.Services.AddTransient<ICreatorRefreshCountCalculator, CreatorRefreshCountCalculator>();

            IHost host = hostBuilder.Build();

            Log.Debug("Application host setup completed.");

            await host.RunAsync();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "An unexpected error occurred causing the Host to terminate.");
            Environment.ExitCode = 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}
