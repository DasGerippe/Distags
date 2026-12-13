using Distags.Contracts;
using Distags.Core.Entities;
using Distags.Core.Projection;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Queries.UserBans;

public class UserBansQueryHandler : IQueryHandler<UserBansQuery, List<UserBanDto>>
{
    private readonly DistagsDbContext _DbContext;

    public UserBansQueryHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<List<UserBanDto>> HandleAsync(UserBansQuery query, CancellationToken cancellationToken = default)
    {
        return await _DbContext.Set<UserBan>()
            .OrderByDescending(userBan => userBan.BannedOn)
            .SelectDto()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
