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

    public Task EnsureInitializedAsync()
    {
        if (IsInitialized)
            return Task.CompletedTask;

        return _InitializationTask ??= LoadUserAsync();
    }

    public async Task RefreshAsync()
    {
        await LoadUserAsync();
        UserChanged?.Invoke();
    }

    public async Task<ApiResult> PatchSettingsAsync(PatchUserSettingsRequest request)
    {
        ApiResult apiResult = await _DistagsApi.PatchUserSettingsAsync(request);
        if (apiResult.IsSuccess)
            await RefreshAsync();

        return apiResult;
    }

    private async Task LoadUserAsync()
    {
        ApiResult<UserResponse> apiResult = await _DistagsApi.GetMeAsync();
        User = apiResult.Value;
        IsInitialized = true;
    }
}
