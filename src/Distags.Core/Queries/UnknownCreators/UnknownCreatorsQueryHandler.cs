using Distags.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Queries.UnknownCreators;

public class UnknownCreatorsQueryHandler : IQueryHandler<UnknownCreatorsQuery, List<long>>
{
    private readonly DistagsDbContext _DbContext;

    public UnknownCreatorsQueryHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public Task<List<long>> HandleAsync(UnknownCreatorsQuery query, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<WorkshopLevel>()
            .Where(level => level.Creator == null)
            .Select(level => level.CreatorId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
