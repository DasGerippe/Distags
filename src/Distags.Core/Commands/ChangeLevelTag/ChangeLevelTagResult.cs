using Distags.Core.Results;

namespace Distags.Core.Commands.ChangeLevelTag;

public union ChangeLevelTagResult(
    Success,
    UnknownLevelError,
    UnknownTagError,
    UnknownUserError,
    UnknownAutoTaggerError,
    UserBannedError,
    UserNotAllowedError,
    CannotChangeAutoTagError,
    MaintenanceActiveError,
    LevelTagExistsError,
    LevelTagNotFoundError,
    CannotRemoveFallbackTagError);
