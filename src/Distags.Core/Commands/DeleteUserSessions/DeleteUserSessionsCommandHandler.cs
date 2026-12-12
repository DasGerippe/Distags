using Distags.Core.Entities;
using Distags.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.DeleteUserSessions;

public class DeleteUserSessionsCommandHandler : ICommandHandler<DeleteUserSessionsCommand, DeleteUserSessionsResult>
{
    private readonly DistagsDbContext _DbContext;

    public DeleteUserSessionsCommandHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<DeleteUserSessionsResult> HandleAsync(
        DeleteUserSessionsCommand command, CancellationToken cancellationToken = default)
    {
        User? user = await _DbContext.Set<User>()
            .Where(user => user.SteamId == command.UserSteamId)
            .Include(user => user.Sessions)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (user == null)
            return new UnknownUserError(command.UserSteamId);

        _DbContext.RemoveRange(user.Sessions);
        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Success.Instance;
    }
}
