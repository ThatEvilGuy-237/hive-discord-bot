using HiveBot.Ids;
using HiveBot.Speaking;
using HiveBot.Tests.Stage;
using HiveBot.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.Tests;

public sealed class SmallThingsTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("hive-bot-storage-").FullName;

    public void Dispose()
    {
        Directory.Delete(folder, true);
    }

    [Fact]
    public void ALongTextIsCutWhereAPersonWouldCutIt()
    {
        string paragraph = string.Join(' ', Enumerable.Repeat("Ravens like shiny things.", 30));
        IReadOnlyList<string> parts = LongText.Split($"{paragraph}\n\n{paragraph}\n\n{paragraph}", 2000);
        Assert.Equal(2, parts.Count);
        Assert.Equal($"{paragraph}\n\n{paragraph}", parts[0]);
        Assert.Equal(paragraph, parts[1]);
        parts = LongText.Split(string.Join(' ', Enumerable.Repeat("word", 1000)), 500);
        Assert.All(parts, (string part) => Assert.True(part.Length <= 500 && part.StartsWith("word", StringComparison.Ordinal) && part.EndsWith("word", StringComparison.Ordinal)));
        Assert.Equal(1000, parts.Sum((string part) => part.Split(' ').Length));
        Assert.Equal(["short"], LongText.Split(" short ", 2000));
        Assert.Empty(LongText.Split("  ", 2000));
        Assert.Equal(4100, LongText.Split(new string('a', 4100), 2000).Sum((string part) => part.Length));
    }

    [Fact]
    public void ABlockOfCodeStaysABlockOfCode()
    {
        string code = "Look:\n```python\n" + string.Join('\n', Enumerable.Range(1, 200).Select((int number) => $"print({number})")) + "\n```\nDone.";
        IReadOnlyList<string> parts = LongText.Split(code, 1000);
        Assert.True(parts.Count > 2);
        Assert.All(parts, (string part) => Assert.Equal(0, part.Split("```").Length % 2 - 1));
        Assert.All(parts, (string part) => Assert.True(part.Length <= 1000));
        Assert.StartsWith("```python\n", parts[1]);
        Assert.Equal(200, parts.Sum((string part) => part.Split("print(").Length - 1));
    }

    [Theory]
    [InlineData("(nothing to add)", true)]
    [InlineData("Nothing to add.", true)]
    [InlineData("  ", true)]
    [InlineData("*(nothing to add)*", true)]
    [InlineData("I have nothing to add to that, except that ravens are lovely.", false)]
    [InlineData("Kraa.", false)]
    public void SilenceIsUnderstood(string text, bool expected)
    {
        Assert.Equal(expected, SilentAnswer.IsSilent(text));
    }

    [Fact]
    public async Task WhatIsStoredStaysThere()
    {
        BotStorage storage = new BotStorage(folder);
        Assert.Null(await storage.ReadAsync<List<string>>("party"));
        await Task.WhenAll(Enumerable.Range(0, 50).Select((int number) => storage.ChangeAsync<List<string>>("party", (List<string>? list) => [.. list ?? [], $"thing {number}"])));
        Assert.Equal(50, (await new BotStorage(folder).ReadAsync<List<string>>("party"))!.Distinct().Count());
        Assert.Equal(["party.json"], Directory.GetFiles(folder).Select(Path.GetFileName));
        await Assert.ThrowsAsync<ArgumentException>(() => storage.ReadAsync<List<string>>("../secrets"));
        await File.WriteAllTextAsync(Path.Combine(folder, "party.json"), "[\"half");
        Assert.Contains("no longer readable", (await Assert.ThrowsAsync<InvalidDataException>(() => storage.ReadAsync<List<string>>("party"))).Message);
        await storage.RemoveAsync("party");
        await storage.RemoveAsync("party");
        Assert.Empty(await storage.ListAsync<string>("party"));
    }

    [Fact]
    public async Task AMethodIsATool()
    {
        await using TestBot bot = await TestBot.StartAsync(null, (IServiceCollection services) => services.AddTools<PartyTools>("raven"));
        IReadOnlyList<ToolInfo> tools = bot.Get<ToolRegistry>().All;
        Assert.Equal([("bring_to_party", false), ("show_party_list", true)], tools.Select((ToolInfo tool) => (tool.Name, tool.ReadsOnly)).Order());
        Assert.True(tools[0].Set.IsFor(TestBot.Raven));
        Assert.False(tools[0].Set.IsFor(new AgentId("owl")));
    }
}
