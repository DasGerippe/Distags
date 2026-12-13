using Distags.Core.Entities;
using Distags.Core.Management;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Commands.RevertContributions;

public class RevertContributionsCommandHandler : ICommandHandler<RevertContributionsCommand>
{
    private readonly DistagsDbContext _DbContext;
    private readonly ContributionReplayer _ContributionReplayer;

    public RevertContributionsCommandHandler(DistagsDbContext dbContext, ContributionReplayer contributionReplayer)
    {
        _DbContext = dbContext;
        _ContributionReplayer = contributionReplayer;
    }

    public async Task HandleAsync(RevertContributionsCommand command, CancellationToken cancellationToken = default)
    {
        DateTimeOffset revertStartDate = command.RevertStartDate ?? DateTimeOffset.MinValue;
        if (revertStartDate.Offset != TimeSpan.Zero)
            revertStartDate = revertStartDate.ToOffset(TimeSpan.Zero);

        List<Contribution> contributionsToRevert = await _DbContext.Set<Contribution>()
            .Where(contribution =>
                !contribution.IsReverted &&
                contribution.User!.SteamId == command.UserSteamId &&
                contribution.ContributedOn >= revertStartDate)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        if (contributionsToRevert.Count == 0)
            return;

        foreach (Contribution contribution in contributionsToRevert)
        {
            contribution.IsReverted = true;
        }
        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        IEnumerable<long> levelIdsToReplay = contributionsToRevert.Select(contribution => contribution.LevelId).Distinct();
        // The contributions are already saved as reverted, so the replay must not be cancelled halfway.
        await ReplayContributionsAsync(levelIdsToReplay, CancellationToken.None).ConfigureAwait(false);
    }

    private async Task ReplayContributionsAsync(IEnumerable<long> levelIds, CancellationToken cancellationToken = default)
    {
        foreach (long levelId in levelIds)
        {
            try
            {
                await _ContributionReplayer.ReplayContributionsAsync(levelId, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                // ignored
            }
        }
    }
}
