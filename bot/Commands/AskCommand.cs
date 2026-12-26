using System.ComponentModel;
using HiveBot;

namespace MyBot.Commands;

public sealed class AskCommand(AgentDoor agent)
{
    [Command("ask", "Ask the agent of this channel something")]
    public async Task<string> Ask([Description("What do you want to know?")] string question)
    {
        string answer = await agent.AskAsync(question);
        return $"> {question}\n{answer}";
    }
}
