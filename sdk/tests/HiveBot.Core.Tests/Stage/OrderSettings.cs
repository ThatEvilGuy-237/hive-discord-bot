using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HiveBot.Tests.Stage;

public sealed class OrderSettings
{
    public enum Hurry
    {
        NoHurry,
        [Description("As fast as you can")]
        Fast,
    }

    [Setting("Is the kitchen open?")]
    public bool IsOpen { get; set; } = true;

    [Setting("Most of one thing", "For one person.")]
    [Range(1, 10)]
    public int Most { get; set; } = 5;

    [Setting("Tip", Group = "Money")]
    public double? Tip { get; set; }

    [Setting("What it says")]
    [Required, MaxLength(40)]
    public string Thanks { get; set; } = "Thanks, {name}! {what} is coming.";

    [Setting("How fast?")]
    public Hurry Speed { get; set; }

    [Setting("How long it takes")]
    [Range(typeof(TimeSpan), "00:00:30", "02:00:00")]
    public TimeSpan Wait { get; set; } = TimeSpan.FromMinutes(10);

    [Setting("On the menu")]
    public List<string> Menu { get; set; } = ["soup", "tea"];

    [Setting("Where the kitchen hears it")]
    public Place? Kitchen { get; set; }

    [Setting("Who cooks")]
    public IReadOnlyList<Role> Cooks { get; set; } = [];

    [Setting("Who takes the order")]
    public Agent? Waiter { get; set; }

    [Setting("Key of the pizza place", Secret = true)]
    public string Key { get; set; } = string.Empty;

    public int NotForThePanel { get; set; } = 7;
}
