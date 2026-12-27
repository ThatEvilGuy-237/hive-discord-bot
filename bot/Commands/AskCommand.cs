using System.ComponentModel;
using HiveBot;

namespace MyBot.Commands;

public sealed class AskCommand(AgentClient agent, AskSettings settings)
{
    [Command("ask", "Ask an agent something")]
    public async Task<string> Ask([Description("What do you want to know?")] string question)
    {
        string answer = await agent.AskAsync(question, settings.Elsewhere);
        return $"> {question}\n{answer}";
    }
}
