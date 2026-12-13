using Distags.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.UpdateUserSessionLastSeen;

public class UpdateUserSessionLastSeenCommandHandler : ICommandHandler<UpdateUserSessionLastSeenCommand>
{
    private readonly DistagsDbContext _DbContext;

    public UpdateUserSessionLastSeenCommandHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task HandleAsync(UpdateUserSessionLastSeenCommand command, CancellationToken cancellationToken = default)
    {
        UserSession? userSession = await _DbContext.Set<UserSession>()
            .Where(userSession => userSession.Token == command.SessionToken)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (userSession == null)
            return;

        userSession.LastSeenOn = DateTimeOffset.UtcNow;
        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
