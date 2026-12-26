using System.ComponentModel.DataAnnotations;
using HiveBot;

namespace MyBot.Commands;

public sealed class RollSettings
{
    [Setting("Most sides on a die")]
    [Range(2, 1000)]
    public int MostSides { get; set; } = 100;

    [Setting("Most dice in one throw")]
    [Range(1, 50)]
    public int MostDice { get; set; } = 10;

    [Setting("What it says on the highest throw", "Leave it empty and it says nothing.")]
    public string Cheer { get; set; } = "The highest there is. {name} is on fire!";
}
