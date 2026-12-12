using Distags.Contracts;
using Distags.Core.Entities;
using Distags.Core.Projection;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Queries.LevelByIdentifier;

public class LevelByIdentifierQueryHandler : IQueryHandler<LevelByIdentifierQuery, LevelDto?>
{
    private readonly DistagsDbContext _DbContext;

    public LevelByIdentifierQueryHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<LevelDto?> HandleAsync(LevelByIdentifierQuery query, CancellationToken cancellationToken = default)
    {
        return query.LevelIdentifier switch
        {
            OfficialLevelIdentifierDto official => await GetOfficialLevelAsync(official.Slug, cancellationToken).ConfigureAwait(false),
            WorkshopLevelIdentifierDto workshop => await GetWorkshopLevelAsync(workshop.WorkshopId, cancellationToken).ConfigureAwait(false),
            _ => throw new ArgumentOutOfRangeException(nameof(query), query.LevelIdentifier, "Unsupported level identifier."),
        };
    }

    private Task<OfficialLevelDto?> GetOfficialLevelAsync(string slug, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<OfficialLevel>()
            .Where(level => level.Slug == slug)
            .SelectDto()
            .FirstOrDefaultAsync(cancellationToken);
    }

    private Task<WorkshopLevelDto?> GetWorkshopLevelAsync(long workshopId, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<WorkshopLevel>()
            .Where(level => level.WorkshopId == workshopId)
            .SelectDto()
            .FirstOrDefaultAsync(cancellationToken);
    }
}
