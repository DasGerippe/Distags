using Distags.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Distags.Api;

public static class DistagsProblemResults
{
    public static ProblemResult ForbiddenChangeAutoTag(string autoTagName)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Cannot Change Auto-Applied Tag",
            Detail = $"You cannot change the tag '{autoTagName}' because it is applied automatically.",
        });
    }

    public static ProblemResult BadRequestRemoveFallbackTag(string fallbackTagName)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Cannot Remove Fallback Tag",
            Detail = $"You cannot remove the fallback tag '{fallbackTagName}' because it is the last one of it's group.",
        });
    }

    public static ProblemResult ForbiddenUserBanned()
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "User Banned",
            Detail = "You cannot change tags because you are banned.",
        });
    }

    public static ProblemResult ForbiddenGuidelinesNotAccepted()
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Guidelines Not Accepted",
            Detail = "You cannot change tags until you have accepted the guidelines.",
        });
    }

    public static ProblemResult ForbiddenBanSelf()
    {
        return ForbiddenBan("You cannot ban yourself.");
    }

    public static ProblemResult ForbiddenBanOtherUser()
    {
        return ForbiddenBan("You cannot ban the user of that Steam ID.");
    }

    private static ProblemResult ForbiddenBan(string detail)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Cannot Ban Steam ID",
            Detail = detail,
        });
    }

    public static ProblemResult MaintenanceActive()
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = "Maintenance Active",
            Detail = "This operation is temporarily unavailable due to maintenance.",
        });
    }

    public static ProblemResult AutoTaggerNotFound(string autoTaggerName)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "AutoTagger not found",
            Detail = $"Could not find AutoTagger '{autoTaggerName}'.",
        });
    }

    public static ProblemResult AutoTaggerAlreadyQueued(string autoTaggerName)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "AutoTagger already queued",
            Detail = $"The AutoTagger '{autoTaggerName}' is already queued and should be run soon.",
        });
    }

    public static ProblemResult LevelNotFound(LevelIdentifierDto levelIdentifier)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Level Not Found",
            Detail = $"Could not find level {levelIdentifier}.",
        });
    }

    public static ProblemResult LevelTagNotFound(LevelIdentifierDto levelIdentifier, string tagName)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Level Tag Not Found",
            Detail = $"Could not find tag '{tagName}' on level {levelIdentifier}.",
        });
    }

    public static ProblemResult LevelTagConflict(LevelIdentifierDto levelIdentifier, string tagName)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Level Tag Already Exists",
            Detail = $"Could not add tag '{tagName}' to level {levelIdentifier} because it is already present.",
        });
    }

    public static ProblemResult TagNotFound(string tagName)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Tag Not Found",
            Detail = $"Could not find tag with name '{tagName}'.",
        });
    }

    public static ProblemResult UserNotFound(long userSteamId)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "User Not Found",
            Detail = $"Could not find user with Steam ID {userSteamId}.",
        });
    }

    public static ProblemResult UserBanNotFound(long steamId)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "User Ban Not Found",
            Detail = $"The Steam ID {steamId} is not banned.",
        });
    }

    public static ProblemResult UserBanConflict(long steamId)
    {
        return new ProblemResult(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Steam ID Already Banned",
            Detail = $"A ban for the Steam ID {steamId} already exists.",
        });
    }

    private static ObjectResult ObjectResult(ProblemDetails problemDetails)
    {
        return new ObjectResult(problemDetails)
        {
            StatusCode = problemDetails.Status ?? StatusCodes.Status400BadRequest,
        };
    }
}
