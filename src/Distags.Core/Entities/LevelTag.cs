namespace Distags.Core.Entities;

public class LevelTag
{
    public long LevelId { get; set; }

    public required Level Level { get; set; }

    public long TagId { get; set; }

    public required Tag Tag { get; set; }
}
