using System.Text;
using System.Text.Json;
using Hive.Client;
using Hive.Contracts.Runs;
using Hive.Contracts.Runs.Events;
using HiveBot.Questions;

namespace HiveBot.Hive;

public sealed class QuestionWriter(BotWords words, TimeProvider time)
{
    private const int LongestValue = 300;
    private const int MostChoices = 4;

    public OpenQuestion Write(RunView run, string agent, Talk talk)
    {
        WaitView wait = (run.Waits ?? []).FirstOrDefault((WaitView one) => one.For == WaitParties.Person)
            ?? throw new InvalidOperationException("The run waits, but not for a person.");
        bool isYesOrNo = wait.Moment is not null;
        string text = isYesOrNo ? AskFor(wait) : wait.Question ?? wait.Text ?? words.MayIDoThis;
        OpenQuestion question = new OpenQuestion(
            Guid.CreateVersion7(), run.Id, wait.Id, wait.Token ?? string.Empty, agent, talk.Place, talk.Person, text, time.GetUtcNow());
        return question with { IsYesOrNo = isYesOrNo, Choices = isYesOrNo ? [] : ChoicesOf(wait) };
    }

    public RunAnswer AnswerOf(OpenQuestion question, QuestionReply reply)
    {
        if (!question.IsYesOrNo)
        {
            return RunAnswer.Instead(reply.Words ?? string.Empty);
        }

        return reply.IsYes ? RunAnswer.GoOn : RunAnswer.Instead($"{reply.By.Name} said no. Do not do this.");
    }

    private static IReadOnlyList<string> ChoicesOf(WaitView wait)
    {
        if (wait.Tool?.Arguments is not JsonElement { ValueKind: JsonValueKind.Object } given || !given.TryGetProperty("choices", out JsonElement choices) || choices.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return [.. choices.EnumerateArray().Where((JsonElement one) => one.ValueKind == JsonValueKind.String).Select((JsonElement one) => one.GetString()!).Take(MostChoices)];
    }

    private string AskFor(WaitView wait)
    {
        StringBuilder text = new StringBuilder(words.MayIDoThis);
        if (wait.Tool is not null)
        {
            text.Append("\n**").Append(WordsOf(wait.Tool.Name)).Append("**");
            if (wait.Tool.Arguments is JsonElement { ValueKind: JsonValueKind.Object } given)
            {
                foreach (JsonProperty one in given.EnumerateObject())
                {
                    text.Append('\n').Append(WordsOf(one.Name)).Append(": ").Append(ShortOf(one.Value));
                }
            }
        }

        return text.ToString();
    }

    private static string WordsOf(string name)
    {
        string plain = name.Replace('_', ' ').Trim();
        return plain.Length == 0 ? name : char.ToUpperInvariant(plain[0]) + plain[1..];
    }

    private static string ShortOf(JsonElement value)
    {
        string text = value.ValueKind == JsonValueKind.String ? value.GetString()! : value.GetRawText();
        return text.Length <= LongestValue ? text : text[..LongestValue] + "…";
    }
}
