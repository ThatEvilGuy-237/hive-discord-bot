using System.ComponentModel;
using HiveBot;

namespace MyBot.Commands;

public sealed class RollCommand(Talk talk, RollSettings settings)
{
    [Command("roll", "Roll some dice")]
    public string Roll([Description("How many sides one die has")] int sides = 20, [Description("How many dice")] int dice = 1)
    {
        int highest = Math.Clamp(sides, 2, settings.MostSides);
        int count = Math.Clamp(dice, 1, settings.MostDice);
        IReadOnlyList<int> thrown = Throw(count, highest);
        string text = $"{talk.Person.Name} rolls {string.Join(" + ", thrown)}";
        if (count > 1)
        {
            text += $" = **{thrown.Sum()}**";
        }

        bool isTheHighest = thrown.All((int number) => number == highest);
        if (isTheHighest && settings.Cheer.Length > 0)
        {
            text += $"\n{settings.Cheer.Fill("name", talk.Person.Name)}";
        }

        return text;
    }

    private static IReadOnlyList<int> Throw(int count, int highest)
    {
        List<int> thrown = [];
        for (int die = 0; die < count; die += 1)
        {
            thrown.Add(Random.Shared.Next(1, highest + 1));
        }

        return thrown;
    }
}
