using Distags.Core.Entities;
using Distags.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.UnbanSteamId;

public class UnbanSteamIdCommandHandler : ICommandHandler<UnbanSteamIdCommand, UnbanSteamIdResult>
{
    private readonly DistagsDbContext _DbContext;

    public UnbanSteamIdCommandHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<UnbanSteamIdResult> HandleAsync(UnbanSteamIdCommand command, CancellationToken cancellationToken = default)
    {
        UserBan? userBan = await _DbContext.Set<UserBan>()
            .Where(userBan => userBan.SteamId == command.SteamId)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (userBan == null)
            return new SteamIdNotBannedError(command.SteamId);

        User? user = await _DbContext.Set<User>()
            .Where(user => user.SteamId == command.SteamId)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        user?.IsBanned = false;

        _DbContext.Remove(userBan);
        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Success.Instance;
    }
}
