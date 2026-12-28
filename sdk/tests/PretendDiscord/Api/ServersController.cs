using Microsoft.AspNetCore.Mvc;
using PretendDiscord.Payloads;
using PretendDiscord.World;

namespace PretendDiscord.Api;

[ApiController]
[Route("api/v10/guilds/{id}")]
public sealed class ServersController(Town town) : PretendController(town)
{
    [HttpGet("members/search")]
    public IReadOnlyList<MemberPayload> Search(string id, string query)
    {
        Server server = Town.Servers.First((Server known) => known.Id == id);
        IEnumerable<Member> found = server.Members.Where((Member member) => member.Name.StartsWith(query, StringComparison.OrdinalIgnoreCase));
        return [.. found.Select((Member member) => member.Describe())];
    }
}
