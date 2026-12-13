using Distags.Core.Management;

namespace Distags.Core.Queries.LastCreatorRefreshDate;

public class LastCreatorRefreshDateQueryHandler : IQueryHandler<LastCreatorRefreshDateQuery, DateTimeOffset?>
{
    private readonly LastCreatorRefreshDateManager _LastCreatorRefreshDateManager;

    public LastCreatorRefreshDateQueryHandler(LastCreatorRefreshDateManager lastCreatorRefreshDateManager)
    {
        _LastCreatorRefreshDateManager = lastCreatorRefreshDateManager;
    }

    public async Task<DateTimeOffset?> HandleAsync(LastCreatorRefreshDateQuery query, CancellationToken cancellationToken = default)
    {
        return await _LastCreatorRefreshDateManager.GetSettingValueAsync(cancellationToken).ConfigureAwait(false);
    }
}
