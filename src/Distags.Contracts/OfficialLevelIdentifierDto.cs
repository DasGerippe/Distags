namespace Distags.Contracts;

public sealed record OfficialLevelIdentifierDto(string Slug) : LevelIdentifierDto
{
    public override LevelType Type => LevelType.Official;

    public override string ToString() => $"{Type.ToString().ToLowerInvariant()}/{Slug}";
}
