using Distags.Api.Binding;
using Distags.Api.Contracts.Levels;
using Distags.Api.Mapping;
using Distags.Api.Security;
using Distags.Contracts;
using Distags.Core;
using Distags.Core.Commands.ChangeLevelTag;
using Distags.Core.Queries.BrowseLevels;
using Distags.Core.Queries.LevelByIdentifier;
using Distags.Core.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace Distags.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class LevelsController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<LevelsPageResponse>> BrowseLevels(
        [FromQuery] BrowseLevelsRequest request,
        [FromServices] IRequestDispatcher dispatcher,
        CancellationToken cancellationToken = default)
    {
        BrowseLevelsQuery query = BrowseLevelsMapper.Map(request);
        LevelsPage levelsPage = await dispatcher.DispatchAsync(query, cancellationToken);
        LevelsPageResponse levelsPageResponse = LevelsPageMapper.Map(levelsPage);
        return Ok(levelsPageResponse);
    }

    [HttpGet(LevelIdentifierModelBinder.RouteTemplate)]
    [AllowAnonymous]
    public async Task<ActionResult<LevelResponse>> GetLevel(
        [ModelBinder(typeof(LevelIdentifierModelBinder))] LevelIdentifierDto levelIdentifier,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        LevelByIdentifierQuery query = new LevelByIdentifierQuery { LevelIdentifier = levelIdentifier };
        LevelDto? levelDto = await requestDispatcher.DispatchAsync(query, cancellationToken);
        if (levelDto == null)
            return DistagsProblemResults.LevelNotFound(levelIdentifier);

        return LevelDetailMapper.Map(levelDto);
    }

    [HttpGet(LevelIdentifierModelBinder.RouteTemplate + "/tags")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<string>>> GetLevelTags(
        [ModelBinder(typeof(LevelIdentifierModelBinder))] LevelIdentifierDto levelIdentifier,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        LevelByIdentifierQuery query = new LevelByIdentifierQuery { LevelIdentifier = levelIdentifier };
        LevelDto? levelDto = await requestDispatcher.DispatchAsync(query, cancellationToken);
        if (levelDto == null)
            return DistagsProblemResults.LevelNotFound(levelIdentifier);

        return levelDto.Tags;
    }

    [HttpPut(LevelIdentifierModelBinder.RouteTemplate + "/tags/{tagName}")]
    [Authorize(Roles = Constants.Roles.Contributor)]
    public async Task<IActionResult> PutLevelTag(
        [ModelBinder(typeof(LevelIdentifierModelBinder))] LevelIdentifierDto levelIdentifier,
        string tagName,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        ChangeLevelTagCommand command = new ChangeLevelTagCommand
        {
            LevelIdentifier = levelIdentifier,
            TagName = tagName,
            UserSteamId = User.FindFirstValue<long>(Constants.Claims.SteamId),
            Action = TagChangeAction.Add,
        };
        ChangeLevelTagResult result = await requestDispatcher.DispatchAsync(command, cancellationToken);

        return MapChangeLevelTagResult(result, Created);
    }

    [HttpDelete(LevelIdentifierModelBinder.RouteTemplate + "/tags/{tagName}")]
    [Authorize(Roles = Constants.Roles.Contributor)]
    public async Task<IActionResult> DeleteLevelTag(
        [ModelBinder(typeof(LevelIdentifierModelBinder))] LevelIdentifierDto levelIdentifier,
        string tagName,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        ChangeLevelTagCommand command = new ChangeLevelTagCommand
        {
            LevelIdentifier = levelIdentifier,
            TagName = tagName,
            UserSteamId = User.FindFirstValue<long>(Constants.Claims.SteamId),
            Action = TagChangeAction.Remove,
        };
        ChangeLevelTagResult result = await requestDispatcher.DispatchAsync(command, cancellationToken);

        return MapChangeLevelTagResult(result, NoContent);
    }

    private IActionResult MapChangeLevelTagResult(ChangeLevelTagResult result, Func<IActionResult> onSuccess)
    {
        return result switch
        {
            Success => onSuccess(),
            UnknownLevelError error => DistagsProblemResults.LevelNotFound(error.LevelIdentifier),
            UnknownTagError error => DistagsProblemResults.TagNotFound(error.TagName),
            UnknownUserError => Unauthorized(),
            UserBannedError => DistagsProblemResults.ForbiddenUserBanned(),
            UserNotAllowedError => DistagsProblemResults.ForbiddenGuidelinesNotAccepted(),
            CannotChangeAutoTagError error => DistagsProblemResults.ForbiddenChangeAutoTag(error.TagName),
            MaintenanceActiveError => DistagsProblemResults.MaintenanceActive(),
            LevelTagExistsError error => DistagsProblemResults.LevelTagConflict(error.LevelIdentifier, error.TagName),
            LevelTagNotFoundError error => DistagsProblemResults.LevelTagNotFound(error.LevelIdentifier, error.TagName),
            CannotRemoveFallbackTagError error => DistagsProblemResults.BadRequestRemoveFallbackTag(error.TagName),
            UnknownAutoTaggerError => throw new UnreachableException("Users cannot change tags on behalf of an AutoTagger."),
        };
    }
}
