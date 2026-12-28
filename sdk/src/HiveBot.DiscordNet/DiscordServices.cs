using HiveBot.DiscordNet.Connection;
using HiveBot.DiscordNet.Interactions;
using HiveBot.DiscordNet.Messages;
using HiveBot.DiscordNet.Rooms;
using HiveBot.DiscordNet.Servers;
using HiveBot.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace HiveBot.DiscordNet;

public static class DiscordServices
{
    private const string PicturesFolder = "pictures";

    public static IServiceCollection AddDiscord(this IServiceCollection services, string folder, DiscordAddress address)
    {
        services.AddSingleton(address);
        services.AddSingleton(new PictureStore(Path.Combine(folder, PicturesFolder)));
        services.AddStore<AgentWebhooks>();
        services.AddSingleton<KnownPeople>();
        services.AddSingleton<MentionWriter>();
        services.AddSingleton<DiscordRooms>();
        services.AddSingleton<MessageReader>();
        services.AddSingleton<TokenCheck>();
        services.AddSingleton<IDiscordHandler, MessageReceiver>();
        services.AddSingleton<IDiscordHandler, ButtonHandler>();
        services.AddSingleton<IDiscordHandler, OpenQuestionResumer>();
        services.AddSingleton<IDiscordHandler, SlashCommandHandler>();
        services.AddSingleton<DiscordGateway>().AddChangesOf<DiscordGateway>();
        services.AddSingleton<ServerMap>();
        services.AddSingleton<BotProfile>();
        return services;
    }
}
