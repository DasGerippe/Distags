using Distags.Contracts;

namespace Distags.Core.Queries.LevelByIdentifier;

public class LevelByIdentifierQuery : IQuery<LevelDto?>
{
    public required LevelIdentifierDto LevelIdentifier { get; set; }
}
