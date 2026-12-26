namespace HiveBot;

public sealed class BotWords
{
    public string MayIDoThis { get; set; } = "May I do this?";

    public string Yes { get; set; } = "Yes, do it";

    public string No { get; set; } = "No";

    public string Answer { get; set; } = "Answer";

    public string SomethingElse { get; set; } = "Something else";

    public string SaidYes { get; set; } = "{name} said yes.";

    public string SaidNo { get; set; } = "{name} said no.";

    public string SaidWords { get; set; } = "{name}: {words}";

    public string NobodyAnswered { get; set; } = "Nobody answered, so I left it.";

    public string AnsweredElsewhere { get; set; } = "Somebody answered this in the Hive.";

    public string AlreadyAnswered { get; set; } = "This has its answer already.";

    public string NotForYou { get; set; } = "Only {name} or somebody who looks after this server can answer this.";

    public string NotForYourRole { get; set; } = "Only somebody with the role {name} can answer this.";

    public string OneMoment { get; set; } = "I first need an answer to my question up there. Then it is your turn.";

    public string CannotThink { get; set; } = "I cannot think right now. Try again in a moment.";

    public string NoAnswer { get; set; } = "I have nothing to say to that.";

    public string NobodyHere { get; set; } = "No agent looks after this channel.";

    public string WentWrong { get; set; } = "That went wrong. The people who look after this bot can see why.";

    public string Forgotten { get; set; } = "Done. I forgot everything about you, and from now on I only hear you when you talk to me. `/listen-again` turns that around.";

    public string ListensAgain { get; set; } = "Good, I hear you again.";

    public string AboutWhenAsked { get; set; } = "It answers when you name me with @ or answer one of its messages.";

    public string AboutAlways { get; set; } = "It answers everything you write.";

    public string AboutSomethingToAdd { get; set; } = "It answers when you name me with @, and it joins in when it has something to add.";

    public string AboutListens { get; set; } = "It also hears what you say to each other, so it knows what you talk about.";

    public string AboutDoesNotListen { get; set; } = "It does not hear what you say to each other.";

    public string AboutRemembers { get; set; } = "It remembers what it learns about you, like a friend would.";

    internal static string Fill(string sentence, string name, string words = "")
    {
        return sentence.Replace("{name}", name, StringComparison.Ordinal).Replace("{words}", words, StringComparison.Ordinal);
    }
}
