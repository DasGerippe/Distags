using Distags.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Queries.LatestWorkshopLevelDate;

public class LatestWorkshopLevelDateQueryHandler : IQueryHandler<LatestWorkshopLevelDateQuery, DateTimeOffset?>
{
    private readonly DistagsDbContext _DbContext;

    public LatestWorkshopLevelDateQueryHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<DateTimeOffset?> HandleAsync(LatestWorkshopLevelDateQuery query, CancellationToken cancellationToken = default)
    {
        DateTimeOffset? latestCreatedDate = await _DbContext.Set<WorkshopLevel>()
            .MaxAsync(level => (DateTimeOffset?)level.CreatedOn, cancellationToken)
            .ConfigureAwait(false);

        DateTimeOffset? latestUpdatedDate = await _DbContext.Set<WorkshopLevel>()
            .MaxAsync(level => (DateTimeOffset?)level.UpdatedOn, cancellationToken)
            .ConfigureAwait(false);

        if (latestCreatedDate == null)
            return latestUpdatedDate;

        if (latestUpdatedDate == null)
            return latestCreatedDate;

        return latestCreatedDate > latestUpdatedDate ? latestCreatedDate : latestUpdatedDate;
    }
}
