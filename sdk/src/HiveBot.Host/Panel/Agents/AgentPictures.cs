using System.Collections.Concurrent;
using Hive.Client;
using Hive.Contracts.Agents;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Hive;

namespace HiveBot.Host.Panel.Agents;

public sealed class AgentPictures(PictureBook own, KnownAgents agents, IHive hive, HostSettings host) : IAgentPictures
{
    private const string Faces = "faces";

    private readonly ConcurrentDictionary<Guid, byte[]> fetched = new ConcurrentDictionary<Guid, byte[]>();

    public string? MarkOf(string agent)
    {
        if (own.ChangedAt(agent) is long changed)
        {
            return $"own-{changed}";
        }

        AgentView? view = agents.Find(agent);
        return view?.Face ?? view?.Picture?.ToString("N");
    }

    public async Task<byte[]?> ReadAsync(string agent, CancellationToken stop)
    {
        AgentView? view = agents.Find(agent);
        return await own.ReadAsync(agent, stop) ?? await ReadFaceAsync(view?.Face, stop) ?? await FetchAsync(agent, view?.Picture, stop);
    }

    private async Task<byte[]?> ReadFaceAsync(string? face, CancellationToken stop)
    {
        string path = Path.Combine(host.Panel, Faces, Path.GetFileName(face ?? string.Empty) + ".png");
        return face is not null && File.Exists(path) ? await File.ReadAllBytesAsync(path, stop) : null;
    }

    private async Task<byte[]?> FetchAsync(string agent, Guid? picture, CancellationToken stop)
    {
        if (picture is not Guid id)
        {
            return null;
        }

        if (fetched.TryGetValue(id, out byte[]? known))
        {
            return known;
        }

        try
        {
            byte[]? fresh = await hive.ReadPictureAsync(agent, stop);
            return fresh is null ? null : fetched.GetOrAdd(id, fresh);
        }
        catch (Exception away) when (away is HiveUnreachableException or HiveRefusedException or NoHiveException)
        {
            return null;
        }
    }
}
