namespace Distags.Core.Results;

public sealed record CannotBanSelfError(long SteamId) : DistagsError;
