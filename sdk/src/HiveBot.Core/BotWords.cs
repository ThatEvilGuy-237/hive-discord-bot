using System.ComponentModel.DataAnnotations;

namespace HiveBot;

public sealed class BotWords
{
    private const string First = "When it asks first";
    private const string Cannot = "When it has no answer";
    private const string Commands = "Commands";
    private const string About = "What /about tells";
    private const int LongestButton = 80;
    private const int LongestTitle = 45;

    [Setting("It wants to change something", Group = First)]
    [Required]
    public string MayIDoThis { get; set; } = "May I do this?";

    [Setting("The button for yes", Group = First)]
    [Required, MaxLength(LongestButton)]
    public string Yes { get; set; } = "Yes, do it";

    [Setting("The button for no", Group = First)]
    [Required, MaxLength(LongestButton)]
    public string No { get; set; } = "No";

    [Setting("The button to answer in words", Group = First)]
    [Required, MaxLength(LongestTitle)]
    public string Answer { get; set; } = "Answer";

    [Setting("The button for another answer", Group = First)]
    [Required, MaxLength(LongestButton)]
    public string SomethingElse { get; set; } = "Something else";

    [Setting("After a yes", Group = First)]
    [Required]
    public string SaidYes { get; set; } = "{name} said yes.";

    [Setting("After a no", Group = First)]
    [Required]
    public string SaidNo { get; set; } = "{name} said no.";

    [Setting("After an answer in words", Group = First)]
    [Required]
    public string SaidWords { get; set; } = "{name}: {words}";

    [Setting("Nobody answered", Group = First)]
    [Required]
    public string NobodyAnswered { get; set; } = "Nobody answered, so I left it.";

    [Setting("Somebody answered in the Hive", Group = First)]
    [Required]
    public string AnsweredElsewhere { get; set; } = "Somebody answered this in the Hive.";

    [Setting("It has its answer already", Group = First)]
    [Required]
    public string AlreadyAnswered { get; set; } = "This has its answer already.";

    [Setting("The wrong person presses", Group = First)]
    [Required]
    public string NotForYou { get; set; } = "Only {name} or somebody who looks after this server can answer this.";

    [Setting("Somebody without the role presses", Group = First)]
    [Required]
    public string NotForYourRole { get; set; } = "Only somebody with the role {name} can answer this.";

    [Setting("Somebody asks while it waits for an answer", Group = First)]
    [Required]
    public string OneMoment { get; set; } = "I first need an answer to my question up there. Then it is your turn.";

    [Setting("It cannot think", Group = Cannot)]
    [Required]
    public string CannotThink { get; set; } = "I cannot think right now. Try again in a moment.";

    [Setting("It has no answer", Group = Cannot)]
    [Required]
    public string NoAnswer { get; set; } = "I have nothing to say to that.";

    [Setting("No agent looks after the channel", Group = Cannot)]
    [Required]
    public string NobodyHere { get; set; } = "No agent looks after this channel.";

    [Setting("A command goes wrong", Group = Commands)]
    [Required]
    public string WentWrong { get; set; } = "That went wrong. The people who look after this bot can see why.";

    [Setting("Only for who looks after the server", Group = Commands)]
    [Required]
    public string CommandNotForYou { get; set; } = "Only somebody who looks after this server can use this.";

    [Setting("Only for one role", Group = Commands)]
    [Required]
    public string CommandNotForYourRole { get; set; } = "Only somebody with the role {name} can use this.";

    [Setting("Only in some channels", Group = Commands)]
    [Required]
    public string CommandNotHere { get; set; } = "This works in {name}.";

    [Setting("After /forget-me", Group = Commands)]
    [Required]
    public string Forgotten { get; set; } = "Done. I forgot everything about you, and from now on I only hear you when you talk to me. `/listen-again` turns that around.";

    [Setting("After /listen-again", Group = Commands)]
    [Required]
    public string ListensAgain { get; set; } = "Good, I hear you again.";

    [Setting("Speaks only when asked", Group = About)]
    public string AboutWhenAsked { get; set; } = "It answers when you name me with @ or answer one of its messages.";

    [Setting("Speaks always", Group = About)]
    public string AboutAlways { get; set; } = "It answers everything you write.";

    [Setting("Speaks when it has something to add", Group = About)]
    public string AboutSomethingToAdd { get; set; } = "It answers when you name me with @, and it joins in when it has something to add.";

    [Setting("Listens along", Group = About)]
    public string AboutListens { get; set; } = "It also hears what you say to each other, so it knows what you talk about.";

    [Setting("Does not listen along", Group = About)]
    public string AboutDoesNotListen { get; set; } = "It does not hear what you say to each other.";

    [Setting("Knows the people", Group = About)]
    public string AboutRemembers { get; set; } = "It remembers what it learns about you, like a friend would.";

    internal static string Fill(string sentence, string name, string words = "")
    {
        return sentence.Replace("{name}", name, StringComparison.Ordinal).Replace("{words}", words, StringComparison.Ordinal);
    }
}
