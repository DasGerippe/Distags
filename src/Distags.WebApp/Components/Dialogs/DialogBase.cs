using Distags.WebApp.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Distags.WebApp.Components.Dialogs;

public abstract class DialogBase : ComponentBase, IAsyncDisposable
{
    private IJSObjectReference? _BootstrapModalModule;

    private bool _Disposed;

    protected abstract string ModalId { get; }

    [Inject]
    public IJSRuntime? JsRuntime { get; set; }

    [Inject]
    public IDialogService? DialogService { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            if (JsRuntime != null && DialogService != null)
            {
                try
                {
                    _BootstrapModalModule = await JsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/bootstrap-modal.js");
                    DialogService.Register(this);
                }
                catch (JSDisconnectedException) { }
            }
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    protected ValueTask ShowAsync()
    {
        return InvokeModalFunctionAsync("showModal");
    }

    protected ValueTask HideAsync()
    {
        return InvokeModalFunctionAsync("hideModal");
    }

    private async ValueTask InvokeModalFunctionAsync(string identifier)
    {
        if (_BootstrapModalModule == null)
            return;

        try
        {
            await _BootstrapModalModule.InvokeVoidAsync(identifier, $"#{ModalId}");
        }
        catch (JSDisconnectedException) { }
    }

    public async ValueTask DisposeAsync()
    {
        if (_Disposed)
            return;

        DialogService?.Unregister(this);

        if (_BootstrapModalModule != null)
        {
            try
            {
                await _BootstrapModalModule.DisposeAsync();
            }
            catch (JSDisconnectedException) { }
        }

        _Disposed = true;
    }
}
