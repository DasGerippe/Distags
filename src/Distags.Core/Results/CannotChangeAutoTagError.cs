namespace Distags.Core.Results;

public sealed record CannotChangeAutoTagError(string TagName) : DistagsError;
