namespace Distags.Core.Results;

public sealed record UnknownTagError(string TagName) : DistagsError;
