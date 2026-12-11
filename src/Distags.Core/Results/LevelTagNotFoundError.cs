using Distags.Contracts;

namespace Distags.Core.Results;

public sealed record LevelTagNotFoundError(LevelIdentifierDto LevelIdentifier, string TagName) : DistagsError;
