using System.ComponentModel;
using HiveBot;

namespace MyBot.Commands;

public sealed class RollCommand(Talk talk)
{
    [Command("roll", "Roll some dice")]
    public string Roll([Description("How many sides one die has")] int sides = 20, [Description("How many dice")] int dice = 1)
    {
        int[] thrown = [.. Enumerable.Range(0, Math.Clamp(dice, 1, 20)).Select((int _) => Random.Shared.Next(1, Math.Clamp(sides, 2, 1000) + 1))];
        string sum = thrown.Length > 1 ? $" = **{thrown.Sum()}**" : string.Empty;
        return $"{talk.Person.Name} rolls {string.Join(" + ", thrown)}{sum}";
    }
}
