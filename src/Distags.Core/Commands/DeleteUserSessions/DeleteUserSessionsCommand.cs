namespace Distags.Core.Commands.DeleteUserSessions;

public class DeleteUserSessionsCommand : ICommand<DeleteUserSessionsResult>
{
    public long UserSteamId { get; set; }
}
