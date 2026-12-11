using Distags.Contracts;

namespace Distags.Core.Results;

public sealed record UnknownLevelError(LevelIdentifierDto LevelIdentifier) : DistagsError;
