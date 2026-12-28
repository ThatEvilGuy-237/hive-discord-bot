using Discord;
using Discord.WebSocket;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Ids;
using HiveBot.Listening;
using HiveBot.Texts;

namespace HiveBot.DiscordNet.Messages;

public sealed class MessageReader(AgentWebhooks webhooks, KnownPeople people)
{
    private const int LongestText = 3900;
    private const int LongestQuote = 120;
    private const string OnlyNamed = "(calls you)";

    public HeardMessage? Read(SocketMessage message, DiscordSocketClient client)
    {
        if (message is not SocketUserMessage said || !IsSaidByAPerson(said))
        {
            return null;
        }

        RememberPeople(said);
        ulong me = client.CurrentUser.Id;
        Place place = PlaceMaker.Of(said.Channel, said.Author, client);
        bool answersTheBot = said.ReferencedMessage is not null && IsOurs(said.ReferencedMessage, me);
        bool isForTheAgent = place.IsPrivate || answersTheBot || MentionWords.Names(said, me);
        string text = ReadText(said, me, !answersTheBot);
        if (text.Length == 0 && !isForTheAgent)
        {
            return null;
        }

        string words = text.Length == 0 ? OnlyNamed : text.Shorten(LongestText);
        HeardMessage heard = new HeardMessage(place, PersonMaker.Of(said.Author), words, isForTheAgent, said.Timestamp);
        return heard with { Id = new MessageId(said.Id.ToString()) };
    }

    private static bool IsSaidByAPerson(SocketUserMessage message)
    {
        return message.Source == MessageSource.User && message.Type is MessageType.Default or MessageType.Reply;
    }

    private static string ReadText(SocketUserMessage said, ulong me, bool withQuote)
    {
        SocketGuild? server = (said.Channel as SocketGuildChannel)?.Guild;
        List<string> parts = [];
        if (withQuote && said.ReferencedMessage is not null)
        {
            parts.Add(ReadQuote(said.ReferencedMessage, me, server));
        }

        MentionWords mentions = new MentionWords(me, server, said.MentionedUsers);
        parts.Add(mentions.Read(said.Content));
        parts.AddRange(said.Attachments.Select(Describe));
        parts.AddRange(said.Stickers.Select((SocketSticker sticker) => $"(sticker: {sticker.Name})"));
        return string.Join(' ', parts.Where((string part) => part.Length > 0));
    }

    private static string ReadQuote(IUserMessage quoted, ulong me, SocketGuild? server)
    {
        MentionWords mentions = new MentionWords(me, server, []);
        string words = mentions.Read(quoted.Content).ReplaceLineEndings(" ");
        return $"(to {PersonMaker.NameOf(quoted.Author)}: \"{words.Shorten(LongestQuote)}\")";
    }

    private static string Describe(Attachment file)
    {
        return $"({KindOf(file).ToWord()}: {file.Filename})";
    }

    private static AttachmentKind KindOf(Attachment file)
    {
        string type = file.ContentType ?? string.Empty;
        if (type.StartsWith("image/", StringComparison.Ordinal))
        {
            return AttachmentKind.Picture;
        }

        if (type.StartsWith("audio/", StringComparison.Ordinal))
        {
            return AttachmentKind.Sound;
        }

        return type.StartsWith("video/", StringComparison.Ordinal) ? AttachmentKind.Video : AttachmentKind.File;
    }

    private void RememberPeople(SocketUserMessage said)
    {
        SocketGuild? server = (said.Channel as SocketGuildChannel)?.Guild;
        people.Remember(said.Channel, said.Author);
        if (said.ReferencedMessage is not null)
        {
            people.Remember(said.Channel, said.ReferencedMessage.Author);
        }

        foreach (SocketUser named in said.MentionedUsers)
        {
            people.Remember(said.Channel, server?.GetUser(named.Id) ?? named);
        }
    }

    private bool IsOurs(IUserMessage message, ulong me)
    {
        bool isAgentWebhook = message.Author.IsWebhook && webhooks.IsOurs(message.Author.Id);
        return isAgentWebhook || message.Author.Id == me;
    }
}
