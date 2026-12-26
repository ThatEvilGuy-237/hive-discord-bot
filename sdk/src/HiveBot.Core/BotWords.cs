using System.ComponentModel.DataAnnotations;

namespace HiveBot;

public sealed class BotWords
{
    [Setting("It wants to change something", Group = SettingGroups.AskingFirst)]
    [Required]
    public string MayIDoThis { get; set; } = "May I do this?";

    [Setting("The button for yes", Group = SettingGroups.AskingFirst)]
    [Required, MaxLength(DiscordLimits.Button)]
    public string Yes { get; set; } = "Yes, do it";

    [Setting("The button for no", Group = SettingGroups.AskingFirst)]
    [Required, MaxLength(DiscordLimits.Button)]
    public string No { get; set; } = "No";

    [Setting("The button to answer in words", Group = SettingGroups.AskingFirst)]
    [Required, MaxLength(DiscordLimits.FormTitle)]
    public string Answer { get; set; } = "Answer";

    [Setting("The button for another answer", Group = SettingGroups.AskingFirst)]
    [Required, MaxLength(DiscordLimits.Button)]
    public string SomethingElse { get; set; } = "Something else";

    [Setting("After a yes", Group = SettingGroups.AskingFirst)]
    [Required]
    public string SaidYes { get; set; } = "{name} said yes.";

    [Setting("After a no", Group = SettingGroups.AskingFirst)]
    [Required]
    public string SaidNo { get; set; } = "{name} said no.";

    [Setting("After an answer in words", Group = SettingGroups.AskingFirst)]
    [Required]
    public string SaidWords { get; set; } = "{name}: {words}";

    [Setting("Nobody answered", Group = SettingGroups.AskingFirst)]
    [Required]
    public string NobodyAnswered { get; set; } = "Nobody answered, so I left it.";

    [Setting("Somebody answered in the Hive", Group = SettingGroups.AskingFirst)]
    [Required]
    public string AnsweredElsewhere { get; set; } = "Somebody answered this in the Hive.";

    [Setting("It has its answer already", Group = SettingGroups.AskingFirst)]
    [Required]
    public string AlreadyAnswered { get; set; } = "This has its answer already.";

    [Setting("The wrong person presses", Group = SettingGroups.AskingFirst)]
    [Required]
    public string NotForYou { get; set; } = "Only {name} or somebody who looks after this server can answer this.";

    [Setting("Somebody without the role presses", Group = SettingGroups.AskingFirst)]
    [Required]
    public string NotForYourRole { get; set; } = "Only somebody with the role {name} can answer this.";

    [Setting("Somebody asks while it waits for an answer", Group = SettingGroups.AskingFirst)]
    [Required]
    public string OneMoment { get; set; } = "I first need an answer to my question up there. Then it is your turn.";

    [Setting("It cannot think", Group = SettingGroups.WithoutAnswer)]
    [Required]
    public string CannotThink { get; set; } = "I cannot think right now. Try again in a moment.";

    [Setting("It has no answer", Group = SettingGroups.WithoutAnswer)]
    [Required]
    public string NoAnswer { get; set; } = "I have nothing to say to that.";

    [Setting("No agent looks after the channel", Group = SettingGroups.WithoutAnswer)]
    [Required]
    public string NobodyHere { get; set; } = "No agent looks after this channel.";

    [Setting("A command goes wrong", Group = SettingGroups.Commands)]
    [Required]
    public string WentWrong { get; set; } = "That went wrong. The people who look after this bot can see why.";

    [Setting("Only for who looks after the server", Group = SettingGroups.Commands)]
    [Required]
    public string CommandNotForYou { get; set; } = "Only somebody who looks after this server can use this.";

    [Setting("Only for one role", Group = SettingGroups.Commands)]
    [Required]
    public string CommandNotForYourRole { get; set; } = "Only somebody with the role {name} can use this.";

    [Setting("Only in some channels", Group = SettingGroups.Commands)]
    [Required]
    public string CommandNotHere { get; set; } = "This works in {name}.";

    [Setting("After /forget-me", Group = SettingGroups.Commands)]
    [Required]
    public string Forgotten { get; set; } = "Done. I forgot everything about you, and from now on I only hear you when you talk to me. `/listen-again` turns that around.";

    [Setting("After /listen-again", Group = SettingGroups.Commands)]
    [Required]
    public string ListensAgain { get; set; } = "Good, I hear you again.";

    [Setting("Speaks only when asked", Group = SettingGroups.About)]
    public string AboutWhenAsked { get; set; } = "It answers when you name me with @ or answer one of its messages.";

    [Setting("Speaks always", Group = SettingGroups.About)]
    public string AboutAlways { get; set; } = "It answers everything you write.";

    [Setting("Speaks when it has something to add", Group = SettingGroups.About)]
    public string AboutSomethingToAdd { get; set; } = "It answers when you name me with @, and it joins in when it has something to add.";

    [Setting("Listens along", Group = SettingGroups.About)]
    public string AboutListens { get; set; } = "It also hears what you say to each other, so it knows what you talk about.";

    [Setting("Does not listen along", Group = SettingGroups.About)]
    public string AboutDoesNotListen { get; set; } = "It does not hear what you say to each other.";

    [Setting("Knows the people", Group = SettingGroups.About)]
    public string AboutRemembers { get; set; } = "It remembers what it learns about you, like a friend would.";

    internal static string Fill(string sentence, string name, string words = "")
    {
        return sentence.Replace("{name}", name, StringComparison.Ordinal).Replace("{words}", words, StringComparison.Ordinal);
    }
}
