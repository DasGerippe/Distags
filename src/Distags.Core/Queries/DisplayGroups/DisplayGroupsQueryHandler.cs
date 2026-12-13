using Distags.Contracts;
using Distags.Core.Entities;
using Distags.Core.Projection;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Queries.DisplayGroups;

public class DisplayGroupsQueryHandler : IQueryHandler<DisplayGroupsQuery, List<DisplayGroupDto>>
{
    private readonly DistagsDbContext _DbContext;

    public DisplayGroupsQueryHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<List<DisplayGroupDto>> HandleAsync(DisplayGroupsQuery query, CancellationToken cancellationToken = default)
    {
        return await _DbContext.Set<DisplayGroup>()
            .OrderBy(displayGroup => displayGroup.Position)
            .SelectDto()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
