using System.ComponentModel;
using HiveBot;

namespace MyBot.Commands;

public sealed class RollCommand(Talk talk, RollSettings settings)
{
    [Command("roll", "Roll some dice")]
    public string Roll([Description("How many sides one die has")] int sides = 20, [Description("How many dice")] int dice = 1)
    {
        int highest = Math.Clamp(sides, 2, settings.MostSides);
        int[] thrown = [.. Enumerable.Range(0, Math.Clamp(dice, 1, settings.MostDice)).Select((int _) => Random.Shared.Next(1, highest + 1))];
        string sum = thrown.Length > 1 ? $" = **{thrown.Sum()}**" : string.Empty;
        bool cheers = settings.Cheer.Length > 0 && thrown.All((int one) => one == highest);
        string cheer = cheers ? $"\n{settings.Cheer.Replace("{name}", talk.Person.Name)}" : string.Empty;
        return $"{talk.Person.Name} rolls {string.Join(" + ", thrown)}{sum}{cheer}";
    }
}
