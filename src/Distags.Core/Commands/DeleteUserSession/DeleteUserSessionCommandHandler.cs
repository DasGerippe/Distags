using Distags.Core.Entities;
using Distags.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.DeleteUserSession;

public class DeleteUserSessionCommandHandler : ICommandHandler<DeleteUserSessionCommand, DeleteUserSessionResult>
{
    private readonly DistagsDbContext _DbContext;

    public DeleteUserSessionCommandHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<DeleteUserSessionResult> HandleAsync(DeleteUserSessionCommand command, CancellationToken cancellationToken = default)
    {
        UserSession? userSession = await _DbContext.Set<UserSession>()
            .Where(userSession => userSession.Token == command.SessionToken)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (userSession == null)
            return new UnknownUserSessionError(command.SessionToken);

        _DbContext.Remove(userSession);
        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Success.Instance;
    }
}
