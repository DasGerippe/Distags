using Distags.Api.Binding;
using Distags.Api.Contracts.Levels;
using Distags.Api.Mapping;
using Distags.Api.Security;
using Distags.Contracts;
using Distags.Core;
using Distags.Core.Commands.ChangeLevelTag;
using Distags.Core.Exceptions;
using Distags.Core.Queries.BrowseLevels;
using Distags.Core.Queries.LevelByIdentifier;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        [FromServices] IRequestDispatcher dispatcher)
    {
        BrowseLevelsQuery query = BrowseLevelsMapper.Map(request);
        LevelsPage levelsPage = await dispatcher.DispatchAsync(query);
        LevelsPageResponse levelsPageResponse = LevelsPageMapper.Map(levelsPage);
        return Ok(levelsPageResponse);
    }

    [HttpGet(LevelIdentifierModelBinder.RouteTemplate)]
    [AllowAnonymous]
    public async Task<ActionResult<LevelResponse>> GetLevel(
        [ModelBinder(typeof(LevelIdentifierModelBinder))] LevelIdentifierDto levelIdentifier,
        [FromServices] IRequestDispatcher requestDispatcher)
    {
        try
        {
            LevelByIdentifierQuery query = new LevelByIdentifierQuery { LevelIdentifier = levelIdentifier };
            LevelDto levelDto = await requestDispatcher.DispatchAsync(query);
            return LevelDetailMapper.Map(levelDto);
        }
        catch (UnknownLevelException)
        {
            return DistagsProblemResults.LevelNotFound(levelIdentifier);
        }
    }

    [HttpGet(LevelIdentifierModelBinder.RouteTemplate + "/tags")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<string>>> GetLevelTags(
        [ModelBinder(typeof(LevelIdentifierModelBinder))] LevelIdentifierDto levelIdentifier,
        [FromServices] IRequestDispatcher requestDispatcher)
    {
        try
        {
            LevelByIdentifierQuery query = new LevelByIdentifierQuery { LevelIdentifier = levelIdentifier };
            LevelDto levelDto = await requestDispatcher.DispatchAsync(query);
            return levelDto.Tags;
        }
        catch (UnknownLevelException)
        {
            return DistagsProblemResults.LevelNotFound(levelIdentifier);
        }
    }

    [HttpPut(LevelIdentifierModelBinder.RouteTemplate + "/tags/{tagName}")]
    [Authorize(Roles = Constants.Roles.Contributor)]
    public async Task<IActionResult> PutLevelTag(
        [ModelBinder(typeof(LevelIdentifierModelBinder))] LevelIdentifierDto levelIdentifier,
        string tagName,
        [FromServices] IRequestDispatcher requestDispatcher)
    {
        try
        {
            ChangeLevelTagCommand command = new ChangeLevelTagCommand
            {
                LevelIdentifier = levelIdentifier,
                TagName = tagName,
                UserSteamId = User.FindFirstValue<long>(Constants.Claims.SteamId),
                Action = TagChangeAction.Add,
            };
            await requestDispatcher.DispatchAsync(command);
            return Created();
        }
        catch (MaintenanceActiveException)
        {
            return DistagsProblemResults.MaintenanceActive();
        }
        catch (CannotChangeAutoTagException)
        {
            return DistagsProblemResults.ForbiddenChangeAutoTag(tagName);
        }
        catch (UnknownLevelException)
        {
            return DistagsProblemResults.LevelNotFound(levelIdentifier);
        }
        catch (UnknownTagException)
        {
            return DistagsProblemResults.TagNotFound(tagName);
        }
        catch (LevelTagExistsException)
        {
            return DistagsProblemResults.LevelTagConflict(levelIdentifier, tagName);
        }
    }

    [HttpDelete(LevelIdentifierModelBinder.RouteTemplate + "/tags/{tagName}")]
    [Authorize(Roles = Constants.Roles.Contributor)]
    public async Task<IActionResult> DeleteLevelTag(
        [ModelBinder(typeof(LevelIdentifierModelBinder))] LevelIdentifierDto levelIdentifier,
        string tagName,
        [FromServices] IRequestDispatcher requestDispatcher)
    {
        try
        {
            ChangeLevelTagCommand command = new ChangeLevelTagCommand
            {
                LevelIdentifier = levelIdentifier,
                TagName = tagName,
                UserSteamId = User.FindFirstValue<long>(Constants.Claims.SteamId),
                Action = TagChangeAction.Remove,
            };
            await requestDispatcher.DispatchAsync(command);
            return NoContent();
        }
        catch (MaintenanceActiveException)
        {
            return DistagsProblemResults.MaintenanceActive();
        }
        catch (CannotChangeAutoTagException)
        {
            return DistagsProblemResults.ForbiddenChangeAutoTag(tagName);
        }
        catch (UnknownLevelException)
        {
            return DistagsProblemResults.LevelNotFound(levelIdentifier);
        }
        catch (UnknownTagException)
        {
            return DistagsProblemResults.TagNotFound(tagName);
        }
        catch (LevelTagNotFoundException)
        {
            return DistagsProblemResults.LevelTagNotFound(levelIdentifier, tagName);
        }
        catch (CannotRemoveFallbackTagException)
        {
            return DistagsProblemResults.BadRequestRemoveFallbackTag(tagName);
        }
    }
}
