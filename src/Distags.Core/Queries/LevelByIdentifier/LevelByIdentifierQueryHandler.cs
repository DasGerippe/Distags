using Distags.Contracts;
using Distags.Core.Entities;
using Distags.Core.Exceptions;
using Distags.Core.Projection;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Queries.LevelByIdentifier;

public class LevelByIdentifierQueryHandler : IQueryHandler<LevelByIdentifierQuery, LevelDto>
{
    private readonly DistagsDbContext _DbContext;

    public LevelByIdentifierQueryHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<LevelDto> HandleAsync(LevelByIdentifierQuery query)
    {
        LevelDto? levelDto = query.LevelIdentifier switch
        {
            OfficialLevelIdentifierDto official => await GetOfficialLevelAsync(official.Slug).ConfigureAwait(false),
            WorkshopLevelIdentifierDto workshop => await GetWorkshopLevelAsync(workshop.WorkshopId).ConfigureAwait(false),
            _ => throw new ArgumentOutOfRangeException(nameof(query), query.LevelIdentifier, "Unsupported level identifier."),
        };

        return levelDto ?? throw new UnknownLevelException();
    }

    private Task<OfficialLevelDto?> GetOfficialLevelAsync(string slug)
    {
        return _DbContext.Set<OfficialLevel>()
            .Where(level => level.Slug == slug)
            .SelectDto()
            .FirstOrDefaultAsync();
    }

    private Task<WorkshopLevelDto?> GetWorkshopLevelAsync(long workshopId)
    {
        return _DbContext.Set<WorkshopLevel>()
            .Where(level => level.WorkshopId == workshopId)
            .SelectDto()
            .FirstOrDefaultAsync();
    }
}
