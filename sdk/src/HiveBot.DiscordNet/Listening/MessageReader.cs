using Discord;
using Discord.WebSocket;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Listening;

namespace HiveBot.DiscordNet.Listening;

public sealed class MessageReader(OwnFaces faces)
{
    private const int LongestText = 3900;
    private const int LongestQuote = 120;
    private const string OnlyNamed = "(calls you)";

    public HeardMessage? Read(SocketMessage message, DiscordSocketClient client)
    {
        if (message is not SocketUserMessage { Source: MessageSource.User } said || said.Type is not (MessageType.Default or MessageType.Reply))
        {
            return null;
        }

        ulong me = client.CurrentUser.Id;
        Place place = PlaceMaker.Of(said.Channel, said.Author, client);
        bool answersTheBot = said.ReferencedMessage is IUserMessage before && IsOurs(before, me);
        bool isForTheAgent = place.IsPrivate || answersTheBot || MentionWords.Names(said, me);
        SocketGuild? server = (said.Channel as SocketGuildChannel)?.Guild;
        List<string> parts = [];
        if (said.ReferencedMessage is IUserMessage quoted && !answersTheBot)
        {
            string words = MentionWords.Read(quoted.Content, me, server, []).ReplaceLineEndings(" ");
            parts.Add($"(to {PersonMaker.NameOf(quoted.Author)}: \"{Shorten(words, LongestQuote)}\")");
        }

        parts.Add(MentionWords.Read(said.Content, me, server, said.MentionedUsers));
        parts.AddRange(said.Attachments.Select(WordsOf));
        parts.AddRange(said.Stickers.Select((SocketSticker sticker) => $"(sticker: {sticker.Name})"));
        string text = string.Join(' ', parts.Where((string part) => part.Length > 0));
        if (text.Length == 0)
        {
            text = isForTheAgent ? OnlyNamed : string.Empty;
        }

        return text.Length == 0 ? null : new HeardMessage(said.Id.ToString(), place, PersonMaker.Of(said.Author), Shorten(text, LongestText), isForTheAgent, said.Timestamp);
    }

    private static string WordsOf(Attachment file)
    {
        string kind = file.ContentType?.Split('/')[0] switch
        {
            "image" => "picture",
            "audio" => "sound",
            "video" => "video",
            _ => "file",
        };
        return $"({kind}: {file.Filename})";
    }

    private static string Shorten(string text, int longest)
    {
        return text.Length <= longest ? text : text[..longest] + "…";
    }

    private bool IsOurs(IUserMessage message, ulong me)
    {
        return message.Author.Id == me || (message.Author.IsWebhook && faces.IsOurs(message.Author.Id));
    }
}
