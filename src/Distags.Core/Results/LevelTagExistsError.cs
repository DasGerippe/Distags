using Distags.Contracts;

namespace Distags.Core.Results;

public sealed record LevelTagExistsError(LevelIdentifierDto LevelIdentifier, string TagName) : DistagsError;
