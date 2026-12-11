using Distags.Contracts;

namespace Distags.Core.Results;

public sealed record CannotRemoveFallbackTagError(LevelIdentifierDto LevelIdentifier, string TagName) : DistagsError;
