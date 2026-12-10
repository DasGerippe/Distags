namespace Distags.Core.Results;

public sealed record UserNotAllowedError(long SteamId) : DistagsError;
