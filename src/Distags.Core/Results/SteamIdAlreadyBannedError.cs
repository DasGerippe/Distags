namespace Distags.Core.Results;

public sealed record SteamIdAlreadyBannedError(long SteamId) : DistagsError;
