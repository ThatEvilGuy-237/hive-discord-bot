using Discord;
using Discord.WebSocket;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Listening;

namespace HiveBot.DiscordNet.Messages;

public sealed class MessageReader(AgentWebhooks webhooks)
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

        ulong me = client.CurrentUser.Id;
        Place place = PlaceMaker.Of(said.Channel, said.Author, client);
        bool answersTheBot = said.ReferencedMessage is not null && IsOurs(said.ReferencedMessage, me);
        bool isForTheAgent = place.IsPrivate || answersTheBot || MentionWords.Names(said, me);
        string text = ReadText(said, me, !answersTheBot);
        if (text.Length == 0 && !isForTheAgent)
        {
            return null;
        }

        string heard = text.Length == 0 ? OnlyNamed : text.Shorten(LongestText);
        return new HeardMessage(said.Id.ToString(), place, PersonMaker.Of(said.Author), heard, isForTheAgent, said.Timestamp);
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
        return $"({KindOf(file)}: {file.Filename})";
    }

    private static string KindOf(Attachment file)
    {
        string type = file.ContentType ?? string.Empty;
        if (type.StartsWith("image/", StringComparison.Ordinal))
        {
            return "picture";
        }

        if (type.StartsWith("audio/", StringComparison.Ordinal))
        {
            return "sound";
        }

        return type.StartsWith("video/", StringComparison.Ordinal) ? "video" : "file";
    }

    private bool IsOurs(IUserMessage message, ulong me)
    {
        bool isAgentWebhook = message.Author.IsWebhook && webhooks.IsOurs(message.Author.Id);
        return isAgentWebhook || message.Author.Id == me;
    }
}
