using Distags.Contracts;
using Distags.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Distags.Core.Queries.StatsSummary;

public class StatsSummaryQueryHandler : IQueryHandler<StatsSummaryQuery, StatsSummaryDto>
{
    private readonly DistagsDbContext _DbContext;

    public StatsSummaryQueryHandler(DistagsDbContext dbContext)
    {
        _DbContext = dbContext;
    }

    public async Task<StatsSummaryDto> HandleAsync(StatsSummaryQuery query, CancellationToken cancellationToken = default)
    {
        StatsSummaryDto statsSummary = new StatsSummaryDto
        {
            LevelTagCount = await GetLevelTagCount(cancellationToken).ConfigureAwait(false),
            LevelCount = await _DbContext.Set<Level>().CountAsync(cancellationToken).ConfigureAwait(false),
            UserContributionCount = await GetUserContributionCount(cancellationToken).ConfigureAwait(false),
            ContributingUserCount = await GetContributingUserCount(cancellationToken).ConfigureAwait(false),
            AutoTaggerContributionCount = await GetAutoTaggerContributionCount(cancellationToken).ConfigureAwait(false),
            ContributingAutoTaggerCount = await GetContributingAutoTaggerCount(cancellationToken).ConfigureAwait(false),
        };

        return statsSummary;
    }

    private Task<int> GetLevelTagCount(CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<LevelTag>().CountAsync(levelTag => !levelTag.Tag.IsFallback, cancellationToken);
    }

    private Task<int> GetUserContributionCount(CancellationToken cancellationToken = default)
    {
        return GetActiveContributions().CountAsync(contribution => contribution.UserId != null, cancellationToken);
    }

    private Task<int> GetContributingUserCount(CancellationToken cancellationToken = default)
    {
        return GetActiveContributions()
            .Where(contribution => contribution.UserId != null)
            .Select(contribution => contribution.UserId)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    private Task<int> GetAutoTaggerContributionCount(CancellationToken cancellationToken = default)
    {
        return GetActiveContributions().CountAsync(contribution => contribution.AutoTaggerId != null, cancellationToken);
    }

    private Task<int> GetContributingAutoTaggerCount(CancellationToken cancellationToken = default)
    {
        return GetActiveContributions()
            .Where(contribution => contribution.AutoTaggerId != null)
            .Select(contribution => contribution.AutoTaggerId)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    private IQueryable<Contribution> GetActiveContributions()
    {
        return _DbContext.Set<Contribution>().Where(contribution => !contribution.IsReverted);
    }
}
