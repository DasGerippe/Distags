using Distags.Api.Contracts.Users;
using Distags.Api.Mapping;
using Distags.Api.Security;
using Distags.Contracts;
using Distags.Core;
using Distags.Core.Commands;
using Distags.Core.Commands.AddUserRole;
using Distags.Core.Commands.RemoveUserRole;
using Distags.Core.Commands.UpdateUserSettings;
using Distags.Core.Queries.UserBySteamId;
using Distags.Core.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Distags.Contracts.Constants;

namespace Distags.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    [HttpGet("me")]
    [Authorize(AuthenticationSchemes = Constants.Authentication.SessionTokenScheme.Name)]
    public async Task<ActionResult<UserResponse>> GetMe(
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        UserBySteamIdQuery query = new UserBySteamIdQuery
        {
            SteamId = User.FindFirstValue<long>(Constants.Claims.SteamId)!.Value,
        };
        UserDto? userDto = await requestDispatcher.DispatchAsync(query, cancellationToken);
        if (userDto == null)
            return Unauthorized();

        UserResponse userResponse = UserMapper.Map(userDto);
        return Ok(userResponse);
    }

    [HttpPatch("me/settings")]
    [Authorize(AuthenticationSchemes = Constants.Authentication.SessionTokenScheme.Name)]
    public async Task<IActionResult> PatchSettings(
        [FromBody] PatchUserSettingsRequest request,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        UpdateUserSettingsCommand command = new UpdateUserSettingsCommand
        {
            SteamId = User.FindFirstValue<long>(Constants.Claims.SteamId)!.Value,
            AcceptsGuidelines = request.AcceptsGuidelines?.Value ?? default(UpdateValue<bool>),
            IsAnonymous = request.IsAnonymous?.Value ?? default(UpdateValue<bool>),
        };

        UpdateUserSettingsResult result = await requestDispatcher.DispatchAsync(command, cancellationToken);

        return result switch
        {
            Success => NoContent(),
            UnknownUserError => Unauthorized(),
        };
    }

    [HttpGet("{userSteamId:long}")]
    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<ActionResult<UserResponse>> GetUser(
        long userSteamId,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        UserBySteamIdQuery query = new UserBySteamIdQuery { SteamId = userSteamId };
        UserDto? userDto = await requestDispatcher.DispatchAsync(query, cancellationToken);
        if (userDto == null)
            return DistagsProblemResults.UserNotFound(userSteamId);

        UserResponse userResponse = UserMapper.Map(userDto);
        return Ok(userResponse);
    }

    [HttpPut("{userSteamId:long}/roles/{role}")]
    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<IActionResult> AddUserRole(
        long userSteamId,
        string role,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        AddUserRoleCommand command = new AddUserRoleCommand
        {
            UserSteamId = userSteamId,
            Role = role,
        };
        AddUserRoleResult result = await requestDispatcher.DispatchAsync(command, cancellationToken);

        return result switch
        {
            Success => NoContent(),
            UnknownUserError error => DistagsProblemResults.UserNotFound(error.SteamId),
        };
    }

    [HttpDelete("{userSteamId:long}/roles/{role}")]
    [Authorize(Roles = UserRoles.Administrator)]
    public async Task<IActionResult> RemoveUserRole(
        long userSteamId,
        string role,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        RemoveUserRoleCommand command = new RemoveUserRoleCommand
        {
            UserSteamId = userSteamId,
            Role = role,
        };
        RemoveUserRoleResult result = await requestDispatcher.DispatchAsync(command, cancellationToken);

        return result switch
        {
            Success => NoContent(),
            UnknownUserError error => DistagsProblemResults.UserNotFound(error.SteamId),
        };
    }
}
