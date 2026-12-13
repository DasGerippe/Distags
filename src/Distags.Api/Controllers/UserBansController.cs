using Distags.Api.Contracts.UserBans;
using Distags.Api.Mapping;
using Distags.Api.Security;
using Distags.Contracts;
using Distags.Core;
using Distags.Core.Commands.BanSteamId;
using Distags.Core.Commands.UnbanSteamId;
using Distags.Core.Queries.UserBanBySteamId;
using Distags.Core.Queries.UserBans;
using Distags.Core.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Distags.Contracts.Constants;

namespace Distags.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class UserBansController : ControllerBase
{
    [HttpGet]
    [Authorize(AuthenticationSchemes = Constants.Authentication.SessionTokenScheme.Name, Roles = UserRoles.Moderator)]
    public async Task<ActionResult<List<UserBanResponse>>> GetUserBans(
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        List<UserBanDto> userBanDtos = await requestDispatcher.DispatchAsync(new UserBansQuery(), cancellationToken);
        List<UserBanResponse> userBanResponses = userBanDtos
            .Select(UserBanMapper.Map)
            .ToList();
        return Ok(userBanResponses);
    }

    [HttpGet("{steamId:long}")]
    [Authorize(AuthenticationSchemes = Constants.Authentication.SessionTokenScheme.Name, Roles = UserRoles.Moderator)]
    public async Task<ActionResult<UserBanResponse>> GetUserBan(
        long steamId,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        UserBanBySteamIdQuery query = new UserBanBySteamIdQuery { SteamId = steamId };
        UserBanDto? userBanDto = await requestDispatcher.DispatchAsync(query, cancellationToken);

        if (userBanDto == null)
            return DistagsProblemResults.UserBanNotFound(steamId);

        UserBanResponse userBanResponse = UserBanMapper.Map(userBanDto);
        return Ok(userBanResponse);
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = Constants.Authentication.SessionTokenScheme.Name, Roles = UserRoles.Moderator)]
    public async Task<IActionResult> PostUserBan(
        [FromBody] CreateUserBanRequest userBanDto,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        BanSteamIdCommand command = new BanSteamIdCommand
        {
            SteamId = userBanDto.SteamId,
            BannerSteamId = User.FindFirstValue<long>(Constants.Claims.SteamId)!.Value,
            Reason = userBanDto.Reason,
        };
        BanSteamIdResult result = await requestDispatcher.DispatchAsync(command, cancellationToken);

        return result switch
        {
            Success => CreatedAtAction(nameof(GetUserBan), new { steamId = userBanDto.SteamId }, null),
            UnknownUserError => Unauthorized(),
            CannotBanSelfError => DistagsProblemResults.ForbiddenBanSelf(),
            CannotBanOtherUserError => DistagsProblemResults.ForbiddenBanOtherUser(),
            SteamIdAlreadyBannedError error => DistagsProblemResults.UserBanConflict(error.SteamId),
        };
    }

    [HttpDelete("{steamId:long}")]
    [Authorize(AuthenticationSchemes = Constants.Authentication.SessionTokenScheme.Name, Roles = UserRoles.Moderator)]
    public async Task<IActionResult> DeleteUserBan(long steamId,
        [FromServices] IRequestDispatcher requestDispatcher,
        CancellationToken cancellationToken = default)
    {
        UnbanSteamIdCommand command = new UnbanSteamIdCommand { SteamId = steamId };
        UnbanSteamIdResult result = await requestDispatcher.DispatchAsync(command, cancellationToken);

        return result switch
        {
            Success => NoContent(),
            SteamIdNotBannedError error => DistagsProblemResults.UserBanNotFound(error.SteamId),
        };
    }
}
