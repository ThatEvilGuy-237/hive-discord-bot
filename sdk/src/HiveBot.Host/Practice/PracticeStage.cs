using Hive.Client;
using HiveBot.Channels;
using HiveBot.Commands;
using HiveBot.Hive;
using HiveBot.Host.Panel;
using HiveBot.Listening;
using HiveBot.Questions;
using HiveBot.Speaking;

namespace HiveBot.Host.Practice;

public sealed class PracticeStage(PracticeRoom room, DeskRoom desks, Listener listener, CommandBook commands, QuestionDesk questions, IHive hive, TimeProvider time)
{
    private const int LongestText = 2000;

    public void Begin(string agent, SpeakWay way)
    {
        desks.Of(PracticeRoom.Place).StartOver();
        room.Begin(agent, way);
    }

    public async Task StartOverAsync(CancellationToken stop)
    {
        if (room.Settings is not ChannelSettings settings)
        {
            return;
        }

        Begin(settings.Agent, settings.Way);
        foreach (Person person in PracticeRoom.People)
        {
            try
            {
                await hive.ForgetAsync(settings.Agent, person.Id, stop);
            }
            catch (HiveRefusedException)
            {
                return;
            }
        }
    }

    public void Say(string name, string text, bool isForTheAgent)
    {
        Person person = PersonCalled(name);
        string words = text.Trim();
        if (words.Length is 0 or > LongestText)
        {
            throw new PanelRefusedException($"Write 1 to {LongestText} characters.");
        }

        ChannelSettings settings = room.Settings ?? throw new PanelRefusedException("Choose an agent first.");
        room.Add(person.Name, words, false);
        if (TypedCommand.Read(words, commands.All) is TypedCommand command)
        {
            _ = Task.Run(() => RunAsync(command, person));
            return;
        }

        listener.Hear(new HeardMessage(string.Empty, PracticeRoom.Place, person, words, isForTheAgent, time.GetUtcNow()), settings, room);
    }

    public void Answer(Guid question, string name, bool isYes, string? words)
    {
        Person person = PersonCalled(name);
        QuestionReply reply = words is not null ? QuestionReply.Say(question, person, words) : isYes ? QuestionReply.Yes(question, person) : QuestionReply.No(question, person);
        if (questions.Answer(reply, new Presser(person, true, [])) is string refusal)
        {
            throw new PanelRefusedException(refusal);
        }
    }

    private static Person PersonCalled(string name)
    {
        return PracticeRoom.People.FirstOrDefault((Person one) => one.Name == name) ?? throw new PanelRefusedException("Nobody in the practice room is called that.");
    }

    private async Task RunAsync(TypedCommand command, Person person)
    {
        CommandAnswer answer;
        using (room.ShowTyping())
        {
            answer = await commands.RunAsync(command.Name, command.Given, new Talk(person, PracticeRoom.Place), CancellationToken.None);
        }

        room.Add($"/{command.Name}", answer.Text, true, answer.IsOnlyForYou);
    }
}
