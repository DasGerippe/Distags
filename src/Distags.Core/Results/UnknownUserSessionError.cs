namespace Distags.Core.Results;

public sealed record UnknownUserSessionError(string SessionToken) : DistagsError;
