using Distags.Core.Entities;

namespace Distags.Core.Filtering.Contributions;

public class ContributionFilterFactory : IQueryableFilterFactory<Contribution, ContributionFilterParameters>
{
    public IQueryableFilter<Contribution> GetQueryableFilter(ContributionFilterParameters filterParams)
    {
        FilterGroup<Contribution> filterGroup = new FilterGroup<Contribution>();

        if (filterParams.UserSteamId != null)
            filterGroup.AddFilter(new UserFilter(filterParams.UserSteamId.Value, filterParams.IgnoreAnonymity));

        if (filterParams.AutoTaggerGuid != null)
            filterGroup.AddFilter(new AutoTaggerFilter(filterParams.AutoTaggerGuid.Value));

        if (filterParams.LevelIdentifier != null)
            filterGroup.AddFilter(new LevelFilter(filterParams.LevelIdentifier));

        if (filterParams.TagName != null)
            filterGroup.AddFilter(new ChangedTagFilter(filterParams.TagName));

        if (filterParams.ContributedAfter != null)
            filterGroup.AddFilter(new SimpleFilter<Contribution>(contribution => contribution.ContributedOn > filterParams.ContributedAfter));

        if (filterParams.ContributedBefore != null)
            filterGroup.AddFilter(new SimpleFilter<Contribution>(contribution => contribution.ContributedOn < filterParams.ContributedBefore));

        return filterGroup;
    }
}
