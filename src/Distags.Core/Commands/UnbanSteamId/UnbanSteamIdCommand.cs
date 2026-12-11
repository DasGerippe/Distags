namespace Distags.Core.Commands.UnbanSteamId;

public class UnbanSteamIdCommand : ICommand<UnbanSteamIdResult>
{
    public long SteamId { get; set; }
}
