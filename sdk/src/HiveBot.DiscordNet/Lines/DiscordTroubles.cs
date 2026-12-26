using System.Net;
using Discord;
using Discord.Net;

namespace HiveBot.DiscordNet.Lines;

public static class DiscordTroubles
{
    public const string UnknownToken = "Discord does not know this token. Copy it again from the page of your bot, or make a new one there with \"Reset Token\".";
    public const string MayNotRead = "Discord does not let the bot read messages yet. Switch on \"Message Content Intent\" on the page of your bot, and connect again.";
    public const string NoAnswer = "Discord does not answer. The bot keeps trying.";

    private const int BadToken = 4004;
    private const int IntentNotAllowed = 4014;

    public static string? FinalWordOf(Exception problem)
    {
        for (Exception? one = problem; one is not null; one = one.InnerException)
        {
            if (one is WebSocketClosedException { CloseCode: BadToken } or HttpException { HttpCode: HttpStatusCode.Unauthorized } or ArgumentException { ParamName: "token" })
            {
                return UnknownToken;
            }

            if (one is WebSocketClosedException { CloseCode: IntentNotAllowed })
            {
                return MayNotRead;
            }
        }

        return null;
    }

    public static string WordsOf(Exception problem)
    {
        return FinalWordOf(problem) ?? (problem is HttpException refused ? WordsOf(refused) : NoAnswer);
    }

    private static string WordsOf(HttpException refused)
    {
        string? detail = refused.Errors.SelectMany((DiscordJsonError one) => one.Errors).Select((DiscordError one) => one.Message).FirstOrDefault();
        return refused.HttpCode == HttpStatusCode.Forbidden
            ? "Discord does not allow the bot to do that. Give it the right to do so on your server."
            : detail ?? refused.Reason ?? $"Discord said no ({(int)refused.HttpCode}).";
    }
}
