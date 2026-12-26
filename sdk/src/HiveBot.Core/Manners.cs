namespace HiveBot;

public sealed class Manners
{
    public TimeSpan Pause { get; set; } = TimeSpan.FromSeconds(20);

    public TimeSpan ShortPause { get; set; } = TimeSpan.FromSeconds(6);

    public TimeSpan LongestPause { get; set; } = TimeSpan.FromSeconds(60);

    public int LinesWithoutPause { get; set; } = 8;

    public TimeSpan StillInTalk { get; set; } = TimeSpan.FromMinutes(3);

    public TimeSpan QuietAfterJoining { get; set; } = TimeSpan.FromMinutes(10);

    public TimeSpan QuietAfterNothing { get; set; } = TimeSpan.FromMinutes(3);

    public TimeSpan HandOver { get; set; } = TimeSpan.FromSeconds(5);

    public TimeSpan WaitForAnAnswer { get; set; } = TimeSpan.FromMinutes(10);

    public TimeSpan LookElsewhere { get; set; } = TimeSpan.FromSeconds(20);

    public TimeSpan SayWhereAgain { get; set; } = TimeSpan.FromHours(12);

    public static Manners ForPractice()
    {
        Manners quick = new Manners();
        quick.Pause = TimeSpan.FromSeconds(4);
        quick.ShortPause = TimeSpan.FromSeconds(3);
        quick.LongestPause = TimeSpan.FromSeconds(15);
        quick.QuietAfterJoining = TimeSpan.FromSeconds(20);
        quick.QuietAfterNothing = TimeSpan.Zero;
        quick.HandOver = TimeSpan.FromSeconds(1);
        return quick;
    }
}
