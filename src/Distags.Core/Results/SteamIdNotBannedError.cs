namespace Distags.Core.Results;

public sealed record SteamIdNotBannedError(long SteamId) : DistagsError;
