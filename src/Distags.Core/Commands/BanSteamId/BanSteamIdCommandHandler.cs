using Distags.Contracts;
using Distags.Core.Entities;
using Distags.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.BanSteamId;

public class BanSteamIdCommandHandler : ICommandHandler<BanSteamIdCommand, BanSteamIdResult>
{
    private readonly DistagsDbContext _DbContext;

    public BanSteamIdCommandHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<BanSteamIdResult> HandleAsync(BanSteamIdCommand command, CancellationToken cancellationToken = default)
    {
        if (command.SteamId == command.BannerSteamId)
            return new CannotBanSelfError(command.SteamId);

        User? banner = await GetUser(command.BannerSteamId, cancellationToken).ConfigureAwait(false);
        if (banner == null)
            return new UnknownUserError(command.BannerSteamId);

        User? bannedUser = await GetUser(command.SteamId, cancellationToken).ConfigureAwait(false);

        if (bannedUser != null && !UserCanBanOtherUser(banner, bannedUser))
            return new CannotBanOtherUserError(command.BannerSteamId, command.SteamId);

        bool isSteamIdBanned = await _DbContext.Set<UserBan>()
            .Where(userBan => userBan.SteamId == command.SteamId)
            .AnyAsync(cancellationToken).ConfigureAwait(false);
        if (isSteamIdBanned)
            return new SteamIdAlreadyBannedError(command.SteamId);

        UserBan userBan = new UserBan
        {
            SteamId = command.SteamId,
            User = bannedUser,
            BannedOn = DateTimeOffset.UtcNow,
            Banner = banner,
            Reason = command.Reason,
        };

        if (bannedUser != null)
        {
            bannedUser.IsBanned = true;
            bannedUser.Roles = [];
        }

        _DbContext.Add(userBan);
        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Success.Instance;
    }

    private Task<User?> GetUser(long steamId, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<User>()
            .Where(user => user.SteamId == steamId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private bool UserCanBanOtherUser(User banner, User bannedUser)
    {
        if (bannedUser.Roles.Contains(Constants.UserRoles.Administrator))
            return false;

        if (bannedUser.Roles.Contains(Constants.UserRoles.Moderator))
            return banner.Roles.Contains(Constants.UserRoles.Administrator);

        return true;
    }
}
