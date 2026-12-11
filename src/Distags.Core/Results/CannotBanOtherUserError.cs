namespace Distags.Core.Results;

public sealed record CannotBanOtherUserError(long BannerSteamId, long SteamId) : DistagsError;
