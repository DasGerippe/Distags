using Distags.Contracts;
using Distags.Core.Entities;
using Distags.Core.Events;
using Distags.Core.Interfaces;
using Distags.Core.Logic;
using Distags.Core.Management;
using Distags.Core.Results;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Distags.Core.Commands.ChangeLevelTag;

public class ChangeLevelTagCommandHandler : ICommandHandler<ChangeLevelTagCommand, ChangeLevelTagResult>
{
    private readonly DistagsDbContext _DbContext;
    private readonly MaintenanceManager _MaintenanceManager;
    private readonly ISequentialLevelActionExecutor _SequentialLevelActionExecutor;
    private readonly LevelTagAdder _LevelTagAdder;
    private readonly LevelTagRemover _LevelTagRemover;
    private readonly ContributionManager _ContributionManager;
    private readonly AppEventQueue _AppEventQueue;

    public ChangeLevelTagCommandHandler(
        DistagsDbContext dbContext,
        MaintenanceManager maintenanceManager,
        ISequentialLevelActionExecutor sequentialLevelActionExecutor,
        LevelTagAdder levelTagAdder,
        LevelTagRemover levelTagRemover,
        ContributionManager contributionManager,
        AppEventQueue appEventQueue)
    {
        _DbContext = dbContext;
        _MaintenanceManager = maintenanceManager;
        _SequentialLevelActionExecutor = sequentialLevelActionExecutor;
        _LevelTagAdder = levelTagAdder;
        _LevelTagRemover = levelTagRemover;
        _ContributionManager = contributionManager;
        _AppEventQueue = appEventQueue;
    }

    public async Task<ChangeLevelTagResult> HandleAsync(ChangeLevelTagCommand command, CancellationToken cancellationToken = default)
    {
        long? levelId = await GetLevelIdAsync(command.LevelIdentifier, cancellationToken).ConfigureAwait(false);
        if (levelId == null)
            return new UnknownLevelError(command.LevelIdentifier);

        Tag? tag = await GetTagAsync(command.TagName, cancellationToken).ConfigureAwait(false);
        if (tag == null)
            return new UnknownTagError(command.TagName);

        User? user = null;
        if (command.UserSteamId != null)
        {
            user = await GetUserAsync(command.UserSteamId.Value, cancellationToken).ConfigureAwait(false);
            if (user == null)
                return new UnknownUserError(command.UserSteamId.Value);
        }

        AutoTagger? autoTagger = null;
        if (command.AutoTaggerGuid != null)
        {
            autoTagger = await GetAutoTaggerAsync(command.AutoTaggerGuid.Value, cancellationToken).ConfigureAwait(false);
            if (autoTagger == null)
                return new UnknownAutoTaggerError(command.AutoTaggerGuid.Value);
        }

        ChangeLevelTagResult allowedResult = await CheckTagChangeAllowedAsync(user, autoTagger, tag, cancellationToken).ConfigureAwait(false);
        if (allowedResult is not Success)
            return allowedResult;

        LevelTagChangeOutcome outcome = await _SequentialLevelActionExecutor
            .ExecuteSequentialForLevelAsync(
                levelId.Value,
                () => ChangeLevelTagAsync(command, levelId.Value, tag, user, autoTagger, cancellationToken),
                cancellationToken)
            .ConfigureAwait(false);

        switch (outcome)
        {
            case Contribution contribution:
                EnqueueEvents(contribution);
                return Success.Instance;
            case UnknownLevelError error:
                return error;
            case LevelTagExistsError error:
                return error;
            case LevelTagNotFoundError error:
                return error;
            case CannotRemoveFallbackTagError error:
                return error;
            default:
                throw new UnreachableException($"Unexpected tag change outcome '{outcome.Value}'.");
        }
    }

    private Task<long?> GetLevelIdAsync(LevelIdentifierDto levelIdentifier, CancellationToken cancellationToken = default)
    {
        return levelIdentifier switch
        {
            OfficialLevelIdentifierDto official => GetOfficialLevelIdAsync(official.Slug, cancellationToken),
            WorkshopLevelIdentifierDto workshop => GetWorkshopLevelIdAsync(workshop.WorkshopId, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(levelIdentifier)),
        };
    }

    private Task<long?> GetOfficialLevelIdAsync(string slug, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<OfficialLevel>()
            .Where(level => level.Slug == slug)
            .Select(level => (long?)level.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private Task<long?> GetWorkshopLevelIdAsync(long workshopId, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<WorkshopLevel>()
            .Where(level => level.WorkshopId == workshopId)
            .Select(level => (long?)level.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private Task<Level?> GetLevelAsync(long levelId, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<Level>()
            .Include(level => ((WorkshopLevel)level).Creator)
            .Include(level => level.Tags)
            .Where(level => level.Id == levelId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private Task<Tag?> GetTagAsync(string tagName, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<Tag>()
            .Include(tag => tag.LogicGroup!.Tags)
            .FirstOrDefaultAsync(tag => tag.Name == tagName, cancellationToken);
    }

    private Task<User?> GetUserAsync(long userSteamId, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<User>()
            .Where(user => user.SteamId == userSteamId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private Task<AutoTagger?> GetAutoTaggerAsync(Guid autoTaggerGuid, CancellationToken cancellationToken = default)
    {
        return _DbContext.Set<AutoTagger>()
            .Where(autoTagger => autoTagger.Guid == autoTaggerGuid)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<ChangeLevelTagResult> CheckTagChangeAllowedAsync(
        User? user, AutoTagger? autoTagger, Tag tag, CancellationToken cancellationToken = default)
    {
        if (user?.IsBanned == true)
            return new UserBannedError(user.SteamId!.Value);

        if (user?.AcceptsGuidelines == false)
            return new UserNotAllowedError(user.SteamId!.Value);

        if (tag.IsAutoTag && (autoTagger == null || user != null))
            return new CannotChangeAutoTagError(tag.Name);

        bool isMaintenanceAffectedUser =
            user != null &&
            !user.Roles.Contains(Constants.UserRoles.Administrator) &&
            !user.Roles.Contains(Constants.UserRoles.Moderator);
        if (isMaintenanceAffectedUser)
        {
            bool isMaintenanceActive = await _MaintenanceManager.GetSettingValueAsync(cancellationToken).ConfigureAwait(false);
            if (isMaintenanceActive)
                return new MaintenanceActiveError();
        }

        return Success.Instance;
    }

    private async Task<LevelTagChangeOutcome> ChangeLevelTagAsync(
        ChangeLevelTagCommand command,
        long levelId,
        Tag tag,
        User? user,
        AutoTagger? autoTagger,
        CancellationToken cancellationToken = default)
    {
        Level? level = await GetLevelAsync(levelId, cancellationToken).ConfigureAwait(false);
        if (level == null)
            return new UnknownLevelError(command.LevelIdentifier);

        DomainResult<List<TagChange>> changeResult = command.Action == TagChangeAction.Add
            ? _LevelTagAdder.AddTagToLevel(level, tag)
            : _LevelTagRemover.RemoveTagFromLevel(level, tag);

        if (!changeResult.IsSuccess)
            return MapDomainError(changeResult.Error, command.LevelIdentifier, tag.Name);

        Contribution contribution =
            _ContributionManager.CreateContribution(level, tag, user, autoTagger, command.Action, changeResult.Value);

        _DbContext.Add(contribution);
        await _DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return contribution;
    }

    private static LevelTagChangeOutcome MapDomainError(DomainError? error, LevelIdentifierDto levelIdentifier, string tagName)
    {
        return error switch
        {
            DomainError.LevelTagAlreadyExists => new LevelTagExistsError(levelIdentifier, tagName),
            DomainError.LevelTagDoesNotExist => new LevelTagNotFoundError(levelIdentifier, tagName),
            DomainError.CannotRemoveFallbackTag => new CannotRemoveFallbackTagError(levelIdentifier, tagName),
            _ => throw new UnreachableException($"Unexpected domain error '{error}'."),
        };
    }

    private void EnqueueEvents(Contribution contribution)
    {
        _AppEventQueue.Enqueue(new ContributionCreatedEvent(contribution));
        _AppEventQueue.Enqueue(new LevelTagsChangedEvent(contribution.Level, contribution.Changes));
    }

    private union LevelTagChangeOutcome(
        Contribution,
        UnknownLevelError,
        LevelTagExistsError,
        LevelTagNotFoundError,
        CannotRemoveFallbackTagError);
}
