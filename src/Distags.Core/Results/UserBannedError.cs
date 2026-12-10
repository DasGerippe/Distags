namespace Distags.Core.Results;

public sealed record UserBannedError(long SteamId) : DistagsError;
