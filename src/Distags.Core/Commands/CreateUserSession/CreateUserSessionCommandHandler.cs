using Distags.Core.Entities;
using Distags.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.CreateUserSession;

public class CreateUserSessionCommandHandler : ICommandHandler<CreateUserSessionCommand, CreateUserSessionResult>
{
    private readonly DistagsDbContext _DbContext;

    public CreateUserSessionCommandHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<CreateUserSessionResult> HandleAsync(CreateUserSessionCommand command, CancellationToken cancellationToken = default)
    {
        User? user = await _DbContext.Set<User>()
            .Where(user => user.SteamId == command.UserSteamId)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (user == null)
            return new UnknownUserError(command.UserSteamId);

        UserSession userSession = new UserSession
        {
            User = user,
            Token = command.SessionToken,
            LastSeenOn = DateTimeOffset.UtcNow,
        };

        _DbContext.Add(userSession);
        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Success.Instance;
    }
}
