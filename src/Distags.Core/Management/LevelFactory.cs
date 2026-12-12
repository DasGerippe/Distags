using Distags.Core.Entities;

namespace Distags.Core.Management;

public class LevelFactory
{
    private readonly FallbackTagProvider _FallbackTagProvider;

    public LevelFactory(FallbackTagProvider fallbackTagProvider)
    {
        _FallbackTagProvider = fallbackTagProvider;
    }

    public async Task<OfficialLevel> CreateOfficialLevelAsync(CancellationToken cancellationToken = default)
    {
        OfficialLevel officialLevel = new OfficialLevel();
        await InitializeLevelAsync(officialLevel, cancellationToken).ConfigureAwait(false);
        return officialLevel;
    }

    public async Task<WorkshopLevel> CreateWorkshopLevelAsync(CancellationToken cancellationToken = default)
    {
        WorkshopLevel workshopLevel = new WorkshopLevel();
        await InitializeLevelAsync(workshopLevel, cancellationToken).ConfigureAwait(false);
        return workshopLevel;
    }

    private async Task InitializeLevelAsync(Level level, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<Tag> fallbackTags = await _FallbackTagProvider.GetFallbackTagsAsync(cancellationToken).ConfigureAwait(false);
        level.Tags.AddRange(fallbackTags);
    }
}
