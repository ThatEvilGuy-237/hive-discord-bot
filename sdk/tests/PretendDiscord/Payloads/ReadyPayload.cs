namespace PretendDiscord.Payloads;

public sealed record ReadyPayload(
    int V, UserPayload User, IReadOnlyList<SleepingServerPayload> Guilds, string SessionId, string ResumeGatewayUrl, ApplicationPayload Application, IReadOnlyList<RoomPayload> PrivateChannels);
