namespace Distags.Core.Commands.DeleteUserSession;

public class DeleteUserSessionCommand : ICommand<DeleteUserSessionResult>
{
    public string SessionToken { get; set; } = string.Empty;
}
