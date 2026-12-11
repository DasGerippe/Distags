namespace Distags.Core.Commands.CreateUserSession;

public class CreateUserSessionCommand : ICommand<CreateUserSessionResult>
{
    public long UserSteamId { get; set; }

    public string SessionToken { get; set; } = string.Empty;
}
