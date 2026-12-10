namespace Distags.Core.Results;

public sealed record UnknownUserError(long SteamId) : DistagsError;
