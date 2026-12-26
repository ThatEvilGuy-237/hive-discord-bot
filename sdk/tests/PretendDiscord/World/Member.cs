using PretendDiscord.Payloads;

namespace PretendDiscord.World;

public sealed record Member(string Id, string Name, bool IsBot = false, bool ManagesTheServer = false)
{
    private const string Joined = "2026-01-04T10:00:00+00:00";
    private const string AllRights = "2248473465835073";
    private const string UsualRights = "1071698660929";

    public List<string> Roles { get; } = [];

    public UserPayload User => new UserPayload(Id, IsBot ? Name : Name.ToLowerInvariant(), IsBot ? null : Name, IsBot ? "4821" : "0", IsBot);

    public MemberPayload Describe(IReadOnlyList<string>? roles = null)
    {
        return new MemberPayload(roles ?? Roles, Joined, false, false, 0, User, ManagesTheServer ? AllRights : UsualRights);
    }
}
