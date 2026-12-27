using System.ComponentModel;

namespace HiveBot.Tests.Stage;

public sealed class TestCommands(Talk talk, AgentClient agent, OrderSettings settings)
{
    public enum Size
    {
        Small,
        Large,
    }

    [Command("ask", "Ask the agent something")]
    public Task<string> Ask([Description("What do you want to know?")] string question)
    {
        return agent.AskAsync(question, settings.Waiter);
    }

    [Command("order", "Order something")]
    public string Order(string what, int howMany = 1, Size size = Size.Large, bool warm = false)
    {
        return $"{talk.Person.Name}: {howMany} {size} {what}{(warm ? ", warm" : string.Empty)}";
    }

    [Command("secret", "Only for you")]
    public CommandAnswer Secret(Person about)
    {
        return CommandAnswer.OnlyForYou($"About {about.Name}");
    }

    [Command("close", "Close the kitchen", Who = WhoMayUse.Caretakers)]
    public string Close()
    {
        return "The kitchen is closed.";
    }

    [Command("break", "Always goes wrong")]
    public string Break()
    {
        throw new InvalidOperationException("The oven is broken.");
    }
}
