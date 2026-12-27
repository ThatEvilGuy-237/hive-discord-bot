using System.Collections.Concurrent;
using Hive.Client;
using Hive.Contracts.Agents;
using HiveBot.DiscordNet.Rooms;
using HiveBot.Hive;
using HiveBot.Ids;
using HiveBot.Storage;

namespace HiveBot.Host.Panel.Agents;

public sealed class AgentPictures(PictureStore chosen, KnownAgents agents, IHive hive, HostSettings settings) : IAgentPictures
{
    private const string FacesFolder = "faces";

    private readonly ConcurrentDictionary<Guid, byte[]> fetched = new ConcurrentDictionary<Guid, byte[]>();

    public string? VersionOf(AgentId agent)
    {
        long? changed = chosen.ChangedAt(agent.Text);
        if (changed is not null)
        {
            return $"own-{changed}";
        }

        AgentView? view = agents.Find(agent);
        return view?.Face ?? view?.Picture?.ToString("N");
    }

    public async Task<byte[]?> ReadAsync(AgentId agent, CancellationToken stop)
    {
        byte[]? chosenPicture = await chosen.ReadAsync(agent.Text, stop);
        if (chosenPicture is not null)
        {
            return chosenPicture;
        }

        AgentView? view = agents.Find(agent);
        if (view is null)
        {
            return null;
        }

        byte[]? face = await ReadFaceAsync(view, stop);
        return face ?? await ReadFromTheHiveAsync(view, stop);
    }

    private async Task<byte[]?> ReadFaceAsync(AgentView agent, CancellationToken stop)
    {
        if (agent.Face is null)
        {
            return null;
        }

        string file = $"{Path.GetFileName(agent.Face)}.png";
        string path = Path.Combine(settings.Panel, FacesFolder, file);
        return File.Exists(path) ? await File.ReadAllBytesAsync(path, stop) : null;
    }

    private async Task<byte[]?> ReadFromTheHiveAsync(AgentView agent, CancellationToken stop)
    {
        if (agent.Picture is null)
        {
            return null;
        }

        Guid id = agent.Picture.Value;
        bool isKnown = fetched.TryGetValue(id, out byte[]? known);
        if (isKnown)
        {
            return known;
        }

        byte[]? fresh = await TryFetchingAsync(agent, stop);
        return fresh is null ? null : fetched.GetOrAdd(id, fresh);
    }

    private async Task<byte[]?> TryFetchingAsync(AgentView agent, CancellationToken stop)
    {
        try
        {
            return await hive.ReadPictureAsync(new AgentId(agent.Name), stop);
        }
        catch (Exception away) when (away is HiveUnreachableException or HiveRefusedException or NoHiveException)
        {
            return null;
        }
    }
}
