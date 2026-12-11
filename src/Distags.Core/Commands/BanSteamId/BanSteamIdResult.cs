using Distags.Core.Results;

namespace Distags.Core.Commands.BanSteamId;

public union BanSteamIdResult(
    Success,
    CannotBanSelfError,
    UnknownUserError,
    CannotBanOtherUserError,
    SteamIdAlreadyBannedError);
