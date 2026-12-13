using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Distags.Core.Events;

public class AppEventDispatcherService : BackgroundService
{
    private readonly AppEventQueue _AppEventQueue;
    private readonly IServiceProvider _ServiceProvider;
    private readonly ILogger<AppEventDispatcherService> _Logger;

    public AppEventDispatcherService(
        AppEventQueue appEventQueue,
        IServiceProvider serviceProvider,
        ILogger<AppEventDispatcherService> logger)
    {
        _AppEventQueue = appEventQueue;
        _ServiceProvider = serviceProvider;
        _Logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (IAppEvent appEvent in _AppEventQueue.DequeueAllAsync(stoppingToken).ConfigureAwait(false))
            {
                await DispatchAsync(appEvent, stoppingToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task DispatchAsync(IAppEvent appEvent, CancellationToken cancellationToken = default)
    {
        IEnumerable<object?> appEventHandlers;
        using IServiceScope scope = _ServiceProvider.CreateScope();

        try
        {
            Type handlerType = typeof(IAppEventHandler<>).MakeGenericType(appEvent.GetType());
            appEventHandlers = scope.ServiceProvider.GetServices(handlerType);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed to resolve handlers for {appEvent}.", appEvent.GetType().Name);
            return;
        }

        foreach (dynamic? appEventHandler in appEventHandlers)
        {
            if (appEventHandler == null)
                continue;

            try
            {
                await appEventHandler.HandleAsync((dynamic)appEvent, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _Logger.LogError(ex, "{appEventHandler} failed to handle {appEvent}.",
                    ((object)appEventHandler).GetType().Name, appEvent.GetType().Name);
            }
        }
    }
}
