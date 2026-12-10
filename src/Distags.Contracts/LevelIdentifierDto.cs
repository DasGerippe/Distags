using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Distags.Contracts;

public abstract record LevelIdentifierDto
{
    public abstract LevelType Type { get; }

    public static bool TryParse(string? identifier, [NotNullWhen(true)] out LevelIdentifierDto? levelIdentifier)
    {
        levelIdentifier = null;

        if (string.IsNullOrEmpty(identifier))
            return false;

        int separatorIndex = identifier.IndexOf('/');
        if (separatorIndex < 0)
            return false;

        return TryParse(identifier[..separatorIndex], identifier[(separatorIndex + 1)..], out levelIdentifier);
    }

    public static bool TryParse(string? levelType, string? levelKey, [NotNullWhen(true)] out LevelIdentifierDto? levelIdentifier)
    {
        levelIdentifier = null;

        if (string.IsNullOrEmpty(levelType) || string.IsNullOrEmpty(levelKey))
            return false;

        if (string.Equals(levelType, nameof(LevelType.Official), StringComparison.OrdinalIgnoreCase))
        {
            levelIdentifier = new OfficialLevelIdentifierDto(levelKey);
            return true;
        }

        if (string.Equals(levelType, nameof(LevelType.Workshop), StringComparison.OrdinalIgnoreCase) &&
            long.TryParse(levelKey, NumberStyles.None, CultureInfo.InvariantCulture, out long workshopId))
        {
            levelIdentifier = new WorkshopLevelIdentifierDto(workshopId);
            return true;
        }

        return false;
    }
}
