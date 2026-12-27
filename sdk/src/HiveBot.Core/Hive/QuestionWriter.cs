using Hive.Contracts.Runs;
using Hive.Contracts.Runs.Events;
using HiveBot.Ids;
using HiveBot.Questions;

namespace HiveBot.Hive;

public sealed class QuestionWriter(BotWords words, TimeProvider time)
{
    private const int MostChoices = DiscordLimits.ButtonsInARow - 1;

    public OpenQuestion Write(RunView run, AgentId agent, Talk talk)
    {
        WaitView wait = FindWaitForAPerson(run);
        HiveWait hiveWait = new HiveWait(run.Id, wait.Id, wait.Token ?? string.Empty);
        OpenQuestion question = new OpenQuestion(Guid.CreateVersion7(), hiveWait, agent, talk, WriteText(wait), time.GetUtcNow());
        return question with { IsYesOrNo = AsksForPermission(wait), Choices = ReadChoices(wait) };
    }

    private static WaitView FindWaitForAPerson(RunView run)
    {
        WaitView? found = run.Waits?.FirstOrDefault((WaitView wait) => wait.For == WaitParties.Person);
        return found ?? throw new InvalidOperationException("The run waits, but not for a person.");
    }

    private static bool AsksForPermission(WaitView wait)
    {
        return wait.Moment is not null;
    }

    private static IReadOnlyList<string> ReadChoices(WaitView wait)
    {
        if (AsksForPermission(wait) || wait.Tool is null)
        {
            return [];
        }

        AskedTool tool = new AskedTool(wait.Tool);
        return [.. tool.ReadChoices().Take(MostChoices)];
    }

    private string WriteText(WaitView wait)
    {
        if (!AsksForPermission(wait))
        {
            return wait.Question ?? wait.Text ?? words.MayIDoThis;
        }

        if (wait.Tool is null)
        {
            return words.MayIDoThis;
        }

        AskedTool tool = new AskedTool(wait.Tool);
        return $"{words.MayIDoThis}\n{tool.Describe()}";
    }
}
