using Distags.Contracts;

namespace Distags.Core.Commands.ChangeLevelTag;

public class ChangeLevelTagCommand : ICommand<ChangeLevelTagResult>
{
    public required LevelIdentifierDto LevelIdentifier { get; set; }

    public string TagName { get; set; } = string.Empty;

    public TagChangeAction Action { get; set; }

    public long? UserSteamId { get; set; }

    public Guid? AutoTaggerGuid { get; set; }
}
