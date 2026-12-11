namespace Distags.Core.Results;

public sealed record Success
{
    public static Success Instance { get; } = new Success();
}
