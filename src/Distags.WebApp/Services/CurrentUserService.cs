using Distags.Api.Contracts.Users;
using Distags.WebApp.DistagsApi;
using Microsoft.AspNetCore.Components;

namespace Distags.WebApp.Services;

/// <summary>
/// Holds the currently logged-in user for the scope (request / circuit).
/// Its state is persisted from prerendering into the interactive circuit, so the user is only fetched once.
/// </summary>
public class CurrentUserService
{
    private readonly DistagsApiClient _DistagsApi;
    private Task? _InitializationTask;

    public CurrentUserService(DistagsApiClient distagsApi)
    {
        _DistagsApi = distagsApi;
    }

    [PersistentState]
    public bool IsInitialized { get; set; }

    [PersistentState]
    public UserResponse? User { get; set; }

    public event Action? UserChanged;

    public Task EnsureInitializedAsync(CancellationToken cancellationToken = default)
    {
        if (IsInitialized)
            return Task.CompletedTask;

        // The shared initialization is not bound to a single caller's token; callers only stop waiting for it.
        _InitializationTask ??= LoadUserAsync(CancellationToken.None);
        return _InitializationTask.WaitAsync(cancellationToken);
    }

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        await LoadUserAsync(cancellationToken);
        UserChanged?.Invoke();
    }

    public async Task<ApiResult> PatchSettingsAsync(PatchUserSettingsRequest request, CancellationToken cancellationToken = default)
    {
        ApiResult apiResult = await _DistagsApi.PatchUserSettingsAsync(request, cancellationToken);
        if (apiResult.IsSuccess)
            await RefreshAsync(cancellationToken);

        return apiResult;
    }

    private async Task LoadUserAsync(CancellationToken cancellationToken = default)
    {
        ApiResult<UserResponse> apiResult = await _DistagsApi.GetMeAsync(cancellationToken);
        User = apiResult.Value;
        IsInitialized = true;
    }
}
