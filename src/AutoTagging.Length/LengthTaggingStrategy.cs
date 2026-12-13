using AutoTagging.Abstractions;
using Distags.Contracts;
using Distags.Core;
using Distags.Core.Queries.AutoTaggerLevels;
using Microsoft.Extensions.Logging;

namespace AutoTagging.Length;

public class LengthTaggingStrategy : ITaggingStrategy
{
    private const string StateKey = "";

    private readonly SeekrDbReader _SeekrDbReader;
    private readonly StateStore _StateStore;
    private readonly IRequestDispatcher _RequestDispatcher;
    private readonly TagChanger _TagChanger;
    private readonly ILogger<LengthTaggingStrategy> _Logger;

    public LengthTaggingStrategy(
        SeekrDbReader seekrDbReader,
        StateStore stateStore,
        IRequestDispatcher requestDispatcher,
        TagChanger tagChanger,
        ILogger<LengthTaggingStrategy> logger)
    {
        _SeekrDbReader = seekrDbReader;
        _StateStore = stateStore;
        _RequestDispatcher = requestDispatcher;
        _TagChanger = tagChanger;
        _Logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        _Logger.LogDebug("Executing {strategy}...", nameof(LengthTaggingStrategy));

        IReadOnlyCollection<LevelStats> levelStats = await _SeekrDbReader.QueryLevelStatsAsync(cancellationToken).ConfigureAwait(false);
        LevelStatsLookup levelStatsLookup = new LevelStatsLookup(levelStats);

        _Logger.LogDebug("Queried {count} level stats...", levelStats.Count);

        LengthTaggingState state = await _StateStore.GetStateAsync<LengthTaggingState>(StateKey, cancellationToken).ConfigureAwait(false);

        List<LevelDto> levels = await _RequestDispatcher.DispatchAsync(new AutoTaggerLevelsQuery(), cancellationToken).ConfigureAwait(false);

        _Logger.LogDebug("Got {count} level to tag.", levels.Count);

        try
        {
            foreach (LevelDto level in levels)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                LevelStats? stats = levelStatsLookup.GetLevelStats(level);
                if (stats == null)
                    continue;

                LengthTagConfidence? lengthTagConfidence = GetLengthTagConfidence(level, stats, state);
                TagDelta tagDelta = CalculateTagDelta(level, stats, lengthTagConfidence);
                await _TagChanger.ApplyTagDeltaAsync(level, tagDelta, cancellationToken).ConfigureAwait(false);

                UpdateAppliedUncertainLevelTags(state, level, lengthTagConfidence);
            }
        }
        finally
        {
            await _StateStore.SetStateAsync(StateKey, state, CancellationToken.None).ConfigureAwait(false);
        }
    }

    private static TagDelta CalculateTagDelta(LevelDto level, LevelStats stats, LengthTagConfidence? lengthTagConfidence)
    {
        TagDelta tagDelta = new TagDelta();

        string wrLengthTagName = LengthTagResolver.GetLengthTagInterval(stats.WorldRecordTime).WrTagName;
        if (!level.Tags.Contains(wrLengthTagName))
            tagDelta.AddTags.Add(wrLengthTagName);

        if (lengthTagConfidence != null && !level.Tags.Contains(lengthTagConfidence.TagName))
            tagDelta.AddTags.Add(lengthTagConfidence.TagName);

        return tagDelta;
    }

    private static void UpdateAppliedUncertainLevelTags(LengthTaggingState state, LevelDto level, LengthTagConfidence? lengthTagConfidence)
    {
        if (lengthTagConfidence == null)
            return;

        if (lengthTagConfidence.Confident)
            state.AppliedUncertainLevelTags.Remove(level.Id);
        else
            state.AppliedUncertainLevelTags[level.Id] = lengthTagConfidence.TagName;
    }

    private static LengthTagConfidence? GetLengthTagConfidence(LevelDto level, LevelStats stats, LengthTaggingState state)
    {
        // Less than 10 entries is too noisy.
        if (stats.EntryCount < 10)
            return null;

        LengthTagInterval lengthTagInterval = LengthTagResolver.GetLengthTagInterval(stats.MedianTime);

        bool confident =
            // 30 or more entries should be pretty stable.
            stats.EntryCount >= 30 ||
            // A confidence interval with at most 80% the width of the length tag's range probably means stable times.
            stats.CiHighTime - stats.CiLowTime <= 0.8 * lengthTagInterval.Length;

        if (!confident)
        {
            string? previousUnconfidentLengthTag = state.AppliedUncertainLevelTags.GetValueOrDefault(level.Id);
            if ((previousUnconfidentLengthTag == null && !level.Tags.Contains("length-unspecified")) ||
                (previousUnconfidentLengthTag != null && !level.Tags.Contains(previousUnconfidentLengthTag)))
                // Length has been set by a user. Do not override since we aren't confident.
                return null;
        }

        return new LengthTagConfidence(lengthTagInterval.TagName, confident);
    }

    private sealed record LengthTagConfidence(string TagName, bool Confident);
}
