namespace Distags.Core.Entities;

public class UserSession
{
    public string Token { get; set; } = string.Empty;

    public long UserId { get; set; }

    public required User User { get; set; }

    public DateTimeOffset LastSeenOn { get; set; }
}
