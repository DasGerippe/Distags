using Distags.Contracts;

namespace Distags.Core.Filtering.Contributions;

public class ContributionFilterParameters
{
    public long? UserSteamId { get; set; }

    public Guid? AutoTaggerGuid { get; set; }

    public LevelIdentifierDto? LevelIdentifier { get; set; }

    public string? TagName { get; set; }

    public DateTimeOffset? ContributedAfter { get; set; }

    public DateTimeOffset? ContributedBefore { get; set; }

    public bool IgnoreAnonymity { get; set; }
}
