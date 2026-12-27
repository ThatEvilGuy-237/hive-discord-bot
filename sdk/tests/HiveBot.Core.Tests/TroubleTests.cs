using System.Net;
using Hive.Client;
using HiveBot.Channels;
using HiveBot.Diaries;
using HiveBot.Tests.Stage;

namespace HiveBot.Tests;

public sealed class TroubleTests : IAsyncLifetime
{
    private const string Sorry = "I cannot think right now. Try again in a moment.";

    private TestBot bot = null!;

    public async Task InitializeAsync()
    {
        bot = await TestBot.StartAsync();
        await bot.UseAsync(SpeakWay.WhenAsked);
    }

    public async Task DisposeAsync()
    {
        await bot.DisposeAsync();
    }

    [Fact]
    public async Task WhoAskedHearsThatItDoesNotWorkAndTheDiarySaysWhy()
    {
        bot.Hive.NextFails(new HiveUnreachableException("The Hive at hive.test did not answer."));
        bot.Say(TestBot.Mira, "raven?", true);
        await bot.SaysAsync($"[m1] {Sorry}");
        bot.Hive.NextFails("There is no key for Claude yet.");
        bot.Say(TestBot.Mira, "raven?", true);
        await bot.SaysAsync($"[m1] {Sorry}", $"[m2] {Sorry}");
        Assert.Equal(["The Hive at hive.test did not answer.", "There is no key for Claude yet."], bot.Diary.Select((DiaryEntry entry) => entry.Text));
    }

    [Fact]
    public async Task TheSameTroubleIsWrittenDownOnce()
    {
        for (int number = 0; number < 5; number += 1)
        {
            bot.Hive.NextFails(new HiveUnreachableException("Away."));
            bot.Say(number % 2 == 0 ? TestBot.Mira : TestBot.Jeff, "raven?", true);
        }

        await TestBot.UntilAsync(() => bot.Room.Said.Count == 5);
        await TestBot.UntilAsync(() => bot.Diary.Single().Times == 5);
        Assert.Equal(5, bot.Diary.Single().Times);
    }

    [Fact]
    public async Task ATalkThatStillWorksGetsAnotherTry()
    {
        bot.Hive.NextFails(new HiveRefusedException(HttpStatusCode.Conflict, "busy", "This conversation is still working on the last message."));
        bot.Say(TestBot.Mira, "raven?", true);
        await bot.PassAsync(1);
        Assert.Empty(bot.Room.Said);
        await bot.PassAsync(2);
        await bot.SaysAsync("[m1] Kraa.");
        Assert.Equal(DiaryKind.Answered, bot.Diary.Single().Kind);
    }

    [Fact]
    public async Task AChannelWhereItMayNotWriteDoesNotStopIt()
    {
        bot.Room.IsLocked = true;
        bot.Say(TestBot.Mira, "raven?", true);
        await TestBot.UntilAsync(() => bot.Diary.Count == 1);
        Assert.Equal("I may not write here.", bot.Diary.Single().Text);
        bot.Room.IsLocked = false;
        bot.Say(TestBot.Mira, "and now?", true);
        await bot.SaysAsync("[m2] Kraa.");
    }

    [Fact]
    public async Task WhenNobodyAskedItKeepsItsTroubleToItself()
    {
        await bot.UseAsync(SpeakWay.SomethingToAdd);
        bot.Hive.NextFails(new HiveUnreachableException("Away."));
        bot.Say(TestBot.Mira, "what a day");
        await bot.PassAsync(21);
        await TestBot.UntilAsync(() => bot.Diary.Count == 1);
        Assert.Empty(bot.Room.Said);
    }
}
