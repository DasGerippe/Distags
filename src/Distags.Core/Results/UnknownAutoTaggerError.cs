namespace Distags.Core.Results;

public sealed record UnknownAutoTaggerError(Guid AutoTaggerGuid) : DistagsError;
