using Distags.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.CreateOrUpdateAutoTagger;

public class CreateOrUpdateAutoTaggerCommandHandler : ICommandHandler<CreateOrUpdateAutoTaggerCommand>
{
    private readonly DistagsDbContext _DbContext;

    public CreateOrUpdateAutoTaggerCommandHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task HandleAsync(CreateOrUpdateAutoTaggerCommand command, CancellationToken cancellationToken = default)
    {
        AutoTagger? autoTagger = await _DbContext.Set<AutoTagger>()
            .Where(autoTagger => autoTagger.Guid == command.Guid)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (autoTagger == null)
        {
            autoTagger = new AutoTagger
            {
                Guid = command.Guid,
            };
            _DbContext.Add(autoTagger);
        }

        if (command.Name.HasValue)
            autoTagger.Name = command.Name.Value;

        if (command.LastRunOn.HasValue)
            autoTagger.LastRunOn = command.LastRunOn.Value;

        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
