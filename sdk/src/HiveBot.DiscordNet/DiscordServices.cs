using HiveBot.DiscordNet.Hands;
using HiveBot.DiscordNet.Lines;
using HiveBot.DiscordNet.Listening;
using HiveBot.DiscordNet.Rooms;
using HiveBot.DiscordNet.Servers;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.DiscordNet;

public static class DiscordServices
{
    private const string PicturesFolder = "pictures";

    public static IServiceCollection AddDiscord(this IServiceCollection services, string folder, WhereDiscordIs where)
    {
        services.AddSingleton(where);
        services.AddSingleton(new PictureStore(Path.Combine(folder, PicturesFolder)));
        services.AddStore<OwnFaces>();
        services.AddSingleton<DiscordRooms>();
        services.AddSingleton<MessageReader>();
        services.AddSingleton<TokenCheck>();
        services.AddSingleton<IOnDiscord, Ears>();
        services.AddSingleton<IOnDiscord, Buttons>();
        services.AddSingleton<IOnDiscord, OldQuestions>();
        services.AddSingleton<IOnDiscord, SlashCommands>();
        services.AddSingleton<DiscordLine>().AddChangesOf<DiscordLine>();
        services.AddSingleton<ServerMap>();
        services.AddSingleton<BotProfile>();
        return services;
    }
}
