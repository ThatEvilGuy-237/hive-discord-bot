using System.Net;
using Discord;
using Discord.Net;

namespace HiveBot.DiscordNet.Connection;

public static class DiscordTroubles
{
    public const string NoAnswer = "Discord does not answer. The bot keeps trying.";

    public const string UnknownToken =
        "Discord does not know this token. Copy it again from the page of your bot, or make a new one there with \"Reset Token\".";

    public const string MayNotRead =
        "Discord does not let the bot read messages yet. Switch on \"Message Content Intent\" on the page of your bot, and connect again.";

    private const string MayNotDoThat = "Discord does not allow the bot to do that. Give it the right to do so on your server.";
    private const string TokenParameter = "token";
    private const int ClosedForItsToken = 4004;
    private const int ClosedForItsIntents = 4014;

    public static string? FindFinalWord(Exception problem)
    {
        if (IsAboutTheToken(problem))
        {
            return UnknownToken;
        }

        if (problem is WebSocketClosedException { CloseCode: ClosedForItsIntents })
        {
            return MayNotRead;
        }

        return problem.InnerException is null ? null : FindFinalWord(problem.InnerException);
    }

    public static string Describe(Exception problem)
    {
        string? final = FindFinalWord(problem);
        if (final is not null)
        {
            return final;
        }

        return problem is HttpException refused ? Describe(refused) : NoAnswer;
    }

    private static bool IsAboutTheToken(Exception problem)
    {
        return problem switch
        {
            WebSocketClosedException closed => closed.CloseCode == ClosedForItsToken,
            HttpException refused => refused.HttpCode == HttpStatusCode.Unauthorized,
            ArgumentException wrong => wrong.ParamName == TokenParameter,
            _ => false,
        };
    }

    private static string Describe(HttpException refused)
    {
        if (refused.HttpCode == HttpStatusCode.Forbidden)
        {
            return MayNotDoThat;
        }

        IEnumerable<DiscordError> details = refused.Errors.SelectMany((DiscordJsonError error) => error.Errors);
        string? reason = details.FirstOrDefault().Message ?? refused.Reason;
        return reason ?? $"Discord said no ({(int)refused.HttpCode}).";
    }
}
