using Hive.Contracts.Agents;
using HiveBot.Hive;
using HiveBot.Texts;

namespace HiveBot.Host.Panel.Agents;

public sealed record NewAgentBody(
    string? DisplayName,
    string? Instructions,
    WayToRemember? Remembers,
    bool KnowsPeople,
    bool Careful,
    string? Face)
{
    public NewAgentRequest ToRequest()
    {
        NewAgentRequest request = new NewAgentRequest();
        request.DisplayName = DisplayName;
        request.Instructions = Instructions;
        request.Remembers = Remembers?.ToWord();
        request.KnowsPeople = KnowsPeople;
        request.Careful = Careful;
        request.Face = Face;
        return request;
    }
}
