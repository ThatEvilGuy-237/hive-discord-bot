using System.ComponentModel.DataAnnotations;
using HiveBot.Settings;

namespace HiveBot;

public sealed class BotTiming
{
    [Setting("Joins in after a pause of", Group = SettingGroups.JoiningIn)]
    [Range(typeof(TimeSpan), "00:00:03", "00:10:00")]
    public TimeSpan Pause { get; set; } = TimeSpan.FromSeconds(20);

    [Setting("When nobody pauses, looks after", Group = SettingGroups.JoiningIn)]
    [Range(typeof(TimeSpan), "00:00:10", "01:00:00")]
    public TimeSpan LongestPause { get; set; } = TimeSpan.FromSeconds(60);

    [Setting("Or after this many messages", Group = SettingGroups.JoiningIn)]
    [Range(2, 100)]
    public int MessagesWithoutPause { get; set; } = 8;

    [Setting("Then keeps quiet for", Group = SettingGroups.JoiningIn)]
    [Range(typeof(TimeSpan), "00:00:00", "1.00:00:00")]
    public TimeSpan QuietAfterJoining { get; set; } = TimeSpan.FromMinutes(10);

    [Setting("Had nothing to add? Looks again after", Group = SettingGroups.JoiningIn)]
    [Range(typeof(TimeSpan), "00:00:00", "1.00:00:00")]
    public TimeSpan QuietAfterNothing { get; set; } = TimeSpan.FromMinutes(3);

    [Setting("Stays in a talk with somebody for", "In that time nobody has to type @ again.", Group = SettingGroups.JoiningIn)]
    [Range(typeof(TimeSpan), "00:00:00", "01:00:00")]
    public TimeSpan StillInTalk { get; set; } = TimeSpan.FromMinutes(3);

    [Setting("In such a talk, answers after a pause of", Group = SettingGroups.JoiningIn)]
    [Range(typeof(TimeSpan), "00:00:01", "00:05:00")]
    public TimeSpan ShortPause { get; set; } = TimeSpan.FromSeconds(6);

    [Setting("Waits for a yes or no for", "After that it leaves it.", Group = SettingGroups.AskingFirst)]
    [Range(typeof(TimeSpan), "00:00:30", "1.00:00:00")]
    public TimeSpan WaitForAnAnswer { get; set; } = TimeSpan.FromMinutes(10);

    public int WaitHours => Math.Clamp((int)Math.Ceiling(WaitForAnAnswer.TotalHours), 1, 24);

    public TimeSpan SendOverheardAfter { get; set; } = TimeSpan.FromSeconds(5);

    public TimeSpan CheckElsewhereEvery { get; set; } = TimeSpan.FromSeconds(20);

    public TimeSpan SayWhereAgain { get; set; } = TimeSpan.FromHours(12);

    public static BotTiming ForPractice()
    {
        BotTiming quick = new BotTiming();
        quick.Pause = TimeSpan.FromSeconds(4);
        quick.ShortPause = TimeSpan.FromSeconds(3);
        quick.LongestPause = TimeSpan.FromSeconds(15);
        quick.QuietAfterJoining = TimeSpan.FromSeconds(20);
        quick.QuietAfterNothing = TimeSpan.Zero;
        quick.SendOverheardAfter = TimeSpan.FromSeconds(1);
        return quick;
    }
}
