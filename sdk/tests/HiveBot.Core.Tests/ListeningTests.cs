using HiveBot.Channels;
using HiveBot.Diaries;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Speaking;
using HiveBot.Tests.Stage;

namespace HiveBot.Tests;

public sealed class ListeningTests : IAsyncLifetime
{
    private TestBot bot = null!;

    public async Task InitializeAsync()
    {
        bot = await TestBot.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await bot.DisposeAsync();
    }

    [Fact]
    public async Task WhoNamesItGetsAnAnswer()
    {
        await bot.UseAsync(SpeakWay.WhenAsked);
        bot.Say(TestBot.Mira, "nice weather");
        string asked = bot.Say(TestBot.Jeff, "what do ravens eat?", true);
        await bot.SaysAsync($"[{asked}] Kraa.");
        await bot.HappensAsync("Jeff asks raven: what do ravens eat?");
        Assert.Contains("#attic", bot.Hive.Asked.Single().Note);
        bot.Say(TestBot.Jeff, "and crows?", true);
        await TestBot.UntilAsync(() => bot.Hive.Asked.Count == 2);
        Assert.Null(bot.Hive.Asked.Last().Note);
    }

    [Fact]
    public async Task WhatWasSaidBeforeComesAlongWhenItListens()
    {
        await bot.UseAsync(SpeakWay.WhenAsked, true);
        bot.Say(TestBot.Mira, "I lost my keys");
        bot.Say(TestBot.Jeff, "again?");
        bot.Say(TestBot.Mira, "where are they?", true);
        await bot.HappensAsync("raven hears Mira: I lost my keys | Jeff: again?", "Mira asks raven: where are they?");
        bot.Say(TestBot.Jeff, "in the fridge");
        await bot.PassAsync(5);
        await bot.HappensAsync("raven hears Mira: I lost my keys | Jeff: again?", "Mira asks raven: where are they?", "raven hears Jeff: in the fridge");
    }

    [Fact]
    public async Task WhereItAnswersEverythingManyLinesGetOneAnswer()
    {
        await bot.UseAsync(SpeakWay.Always);
        bot.Hive.Hold = new TaskCompletionSource();
        bot.Say(TestBot.Mira, "hello");
        await TestBot.UntilAsync(() => bot.Hive.Asked.Count == 1);
        bot.Say(TestBot.Mira, "are you there");
        bot.Say(TestBot.Jeff, "hey raven");
        bot.Hive.Hold.SetResult();
        await bot.SaysAsync("Kraa.", "Kraa.");
        await bot.HappensAsync("Mira asks raven: hello", "raven hears Mira: are you there", "Jeff asks raven: hey raven");
    }

    [Fact]
    public async Task WhoAsksManyTimesInARowGetsOneAnswerAndNobodyIsPassedOver()
    {
        await bot.UseAsync(SpeakWay.WhenAsked);
        bot.Hive.Hold = new TaskCompletionSource();
        bot.Say(TestBot.Mira, "raven", true);
        await TestBot.UntilAsync(() => bot.Hive.Asked.Count == 1);
        bot.Say(TestBot.Jeff, "raven!", true);
        bot.Say(TestBot.Jeff, "RAVEN", true);
        bot.Say(TestBot.Mira, "are you there?", true);
        bot.Say(TestBot.Jeff, "raven?!", true);
        bot.Hive.Hold.SetResult();
        await bot.HappensAsync("Mira asks raven: raven", "raven hears Jeff: raven!", "Jeff asks raven: RAVEN", "Mira asks raven: are you there?", "Jeff asks raven: raven?!");
    }

    [Fact]
    public async Task ItJoinsInAfterAPauseAndThenKeepsQuietForAWhile()
    {
        await bot.UseAsync(SpeakWay.SomethingToAdd);
        bot.Say(TestBot.Mira, "what was that film with the lighthouse?");
        await bot.PassAsync(10);
        bot.Say(TestBot.Jeff, "no idea");
        await bot.PassAsync(15);
        Assert.Empty(bot.Hive.Happened);
        await bot.PassAsync(6);
        await bot.SaysAsync("Kraa.");
        await bot.HappensAsync("raven hears Mira: what was that film with the lighthouse?", "Jeff asks raven: no idea");
        Assert.Contains("(nothing to add)", bot.Hive.Asked.Single().Note);
        Assert.Equal(DiaryKind.JoinedIn, bot.Diary.Single().Kind);

        await bot.PassAsync(200);
        bot.Say(TestBot.Mira, "anyway");
        await bot.PassAsync(5);
        await bot.PassAsync(60);
        Assert.Single(bot.Hive.Asked);
        Assert.Equal("raven hears Mira: anyway", bot.Hive.Happened[^1]);
        await bot.PassAsync(600);
        bot.Say(TestBot.Mira, "what a day");
        await bot.PassAsync(21);
        await TestBot.UntilAsync(() => bot.Hive.Asked.Count == 2);
        Assert.Equal(2, bot.Hive.Asked.Count);
    }

    [Fact]
    public async Task WhenItHasNothingToAddNobodySeesIt()
    {
        await bot.UseAsync(SpeakWay.SomethingToAdd);
        bot.Hive.NextSays("(nothing to add)");
        bot.Say(TestBot.Mira, "see you at six");
        await bot.PassAsync(21);
        await TestBot.UntilAsync(() => bot.Diary.Count == 1);
        Assert.Empty(bot.Room.Said);
        Assert.Equal(DiaryKind.SaidNothing, bot.Diary.Single().Kind);
    }

    [Fact]
    public async Task WhoItJustSpokeWithGetsAQuickAnswer()
    {
        await bot.UseAsync(SpeakWay.SomethingToAdd);
        bot.Say(TestBot.Mira, "raven, a joke please", true);
        await bot.SaysAsync("[m1] Kraa.");
        bot.Say(TestBot.Mira, "haha, another one");
        await bot.PassAsync(7);
        await bot.SaysAsync("[m1] Kraa.", "Kraa.");
        Assert.Contains("a moment ago", bot.Hive.Asked.Last().Note);
    }

    [Fact]
    public void APauseCountsFromWhenALineWasSaidButNeverFromBeforeItsOwnAnswer()
    {
        DateTimeOffset evening = new DateTimeOffset(2026, 12, 26, 20, 0, 0, TimeSpan.Zero);
        JoinInTimer joinIn = new JoinInTimer(new BotTiming());
        joinIn.AddMessage(TestBot.Mira.Id, evening);
        Assert.Equal(evening.AddSeconds(20), joinIn.NextCheck);
        joinIn.AgentSpoke(TestBot.Mira.Id, false, evening.AddSeconds(30));
        joinIn.AddMessage(TestBot.Mira.Id, evening.AddSeconds(25));
        Assert.Equal(evening.AddSeconds(36), joinIn.NextCheck);
    }

    [Fact]
    public async Task ABusyTalkIsNotWaitedOutForever()
    {
        await bot.UseAsync(SpeakWay.SomethingToAdd);
        for (int number = 1; number <= 8; number += 1)
        {
            bot.Say(number % 2 == 0 ? TestBot.Mira : TestBot.Jeff, $"line {number}");
        }

        await bot.SaysAsync("Kraa.");
    }

    [Fact]
    public async Task WhoWantsToBeLeftAloneIsOnlyHeardWhenTheyAsk()
    {
        await bot.UseAsync(SpeakWay.WhenAsked, true);
        await bot.Get<OptedOutPeople>().AddAsync(TestBot.Mira.Id, CancellationToken.None);
        bot.Say(TestBot.Mira, "a secret");
        bot.Say(TestBot.Jeff, "raven, hi", true);
        bot.Say(TestBot.Mira, "raven, me too", true);
        await bot.HappensAsync("Jeff asks raven: raven, hi", "Mira asks raven: raven, me too");
    }

    [Fact]
    public async Task AChannelThatIsOffHearsNothing()
    {
        await bot.UseAsync(SpeakWay.Always, true, false);
        bot.Say(TestBot.Mira, "raven?", true);
        await bot.PassAsync(60);
        Assert.Empty(bot.Hive.Happened);
    }

    [Fact]
    public async Task InPrivateQuickMessagesBecomeOneQuestion()
    {
        await bot.UseAsync(SpeakWay.WhenAsked, false, true, PlaceId.PrivateTalks);
        Place alone = new Place(new PlaceId("dm-1"), "Mira", PlaceKind.Private);
        bot.Hive.Hold = new TaskCompletionSource();
        bot.Say(TestBot.Mira, "hi", true, alone);
        await TestBot.UntilAsync(() => bot.Hive.Asked.Count == 1);
        bot.Say(TestBot.Mira, "I have a question", true, alone);
        bot.Say(TestBot.Mira, "about owls", true, alone);
        bot.Hive.Hold.SetResult();
        await bot.HappensAsync("Mira asks raven: hi", "Mira asks raven: I have a question\nabout owls");
        await bot.SaysAsync("[m1] Kraa.", "[m3] Kraa.");
        Assert.Contains("private talk", bot.Hive.Asked.First().Note);
        await TestBot.UntilAsync(() => bot.Diary.Count == 2);
        Assert.All(bot.Diary, (DiaryEntry entry) => Assert.Equal((string.Empty, "in private", "Mira"), (entry.Text, entry.PlaceName, entry.Person)));
        Assert.DoesNotContain(bot.Hive.Happened, (string text) => text.Contains("hears", StringComparison.Ordinal));
    }
}
