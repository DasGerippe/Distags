using Distags.Core.Entities;
using Distags.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.RemoveUserRole;

public class RemoveUserRoleCommandHandler : ICommandHandler<RemoveUserRoleCommand, RemoveUserRoleResult>
{
    private readonly DistagsDbContext _DbContext;

    public RemoveUserRoleCommandHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<RemoveUserRoleResult> HandleAsync(RemoveUserRoleCommand command, CancellationToken cancellationToken = default)
    {
        User? user = await _DbContext.Set<User>()
            .Where(user => user.SteamId == command.UserSteamId)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        if (user == null)
            return new UnknownUserError(command.UserSteamId);

        user.Roles.Remove(command.Role);

        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Success.Instance;
    }
}
