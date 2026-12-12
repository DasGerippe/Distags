using Distags.Core.Entities;
using Distags.Core.Results;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.UpdateUserSettings;

public class UpdateUserSettingsCommandHandler : ICommandHandler<UpdateUserSettingsCommand, UpdateUserSettingsResult>
{
    private readonly DistagsDbContext _DbContext;

    public UpdateUserSettingsCommandHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<UpdateUserSettingsResult> HandleAsync(
        UpdateUserSettingsCommand command, CancellationToken cancellationToken = default)
    {
        User? user = await _DbContext.Set<User>()
            .Where(user => user.SteamId == command.SteamId)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (user == null)
            return new UnknownUserError(command.SteamId);

        if (command.AcceptsGuidelines.HasValue)
            user.AcceptsGuidelines = command.AcceptsGuidelines.Value;

        if (command.IsAnonymous.HasValue)
            user.IsAnonymous = command.IsAnonymous.Value;

        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Success.Instance;
    }
}
