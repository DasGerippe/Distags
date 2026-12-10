using Distags.Contracts;
using Distags.Core.Entities;

namespace Distags.Core.Filtering.Contributions;

public class LevelFilter : IQueryableFilter<Contribution>
{
    private readonly LevelIdentifierDto _LevelIdentifier;

    public LevelFilter(LevelIdentifierDto levelIdentifier)
    {
        _LevelIdentifier = levelIdentifier;
    }

    public IQueryable<Contribution> Filter(IQueryable<Contribution> source)
    {
        return _LevelIdentifier switch
        {
            OfficialLevelIdentifierDto official => source
                .Where(contribution => (contribution.Level as OfficialLevel)!.Slug == official.Slug),
            WorkshopLevelIdentifierDto workshop => source
                .Where(contribution => (contribution.Level as WorkshopLevel)!.WorkshopId == workshop.WorkshopId),
            _ => throw new ArgumentOutOfRangeException(nameof(_LevelIdentifier), _LevelIdentifier, "Unknown level identifier type."),
        };
    }
}
