namespace Distags.Contracts;

public sealed record WorkshopLevelIdentifierDto(long WorkshopId) : LevelIdentifierDto
{
    public override LevelType Type => LevelType.Workshop;

    public override string ToString() => $"{Type.ToString().ToLowerInvariant()}/{WorkshopId}";
}
