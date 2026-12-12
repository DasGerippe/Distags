using Distags.Contracts;
using Distags.Core.Entities;
using Distags.Core.Projection;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Queries.UserBySteamId;

public class UserBySteamIdQueryHandler : IQueryHandler<UserBySteamIdQuery, UserDto?>
{
    private readonly DistagsDbContext _DbContext;

    public UserBySteamIdQueryHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<UserDto?> HandleAsync(UserBySteamIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _DbContext.Set<User>()
            .Where(user => user.SteamId == query.SteamId)
            .SelectDto()
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
