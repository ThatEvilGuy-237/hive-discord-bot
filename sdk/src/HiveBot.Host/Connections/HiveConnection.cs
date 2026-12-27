using Hive.Client;
using Hive.Contracts.Agents;
using HiveBot.Hive;
using HiveBot.Host.Live;
using HiveBot.Host.Panel;
using HiveBot.Host.Settings;

namespace HiveBot.Host.Connections;

public sealed class HiveConnection(BotSettingsStore settings, SecretProtector secrets, HiveGateway hive, KnownAgents agents, LiveUpdates live)
{
    public HiveState State { get; private set; } = new HiveState(false);

    public async Task ConnectWithSavedKeyAsync(CancellationToken stop)
    {
        string? address = settings.Now.HiveAddress;
        string? key = secrets.Unprotect(settings.Now.HiveKey);
        if (address is null || key is null)
        {
            return;
        }

        hive.Connect(new Uri(address), key);
        await TryReadingAgentsAsync(stop);
    }

    public async Task ConnectAsync(string? typedAddress, string? typedKey, CancellationToken stop)
    {
        Uri address = HiveAddress.Read(typedAddress);
        string key = (typedKey ?? string.Empty).Trim();
        if (key.Length == 0)
        {
            throw new PanelRefusedException("Paste a key of the Hive.");
        }

        IReadOnlyList<AgentView> found = await AskForAgentsAsync(address, key, stop);
        await settings.ChangeAsync((BotSettings before) => before with { HiveAddress = address.AbsoluteUri, HiveKey = secrets.Protect(key) }, stop);
        hive.Connect(address, key);
        Remember(found, address);
    }

    public async Task DisconnectAsync(CancellationToken stop)
    {
        await settings.ChangeAsync((BotSettings before) => before with { HiveAddress = null, HiveKey = null }, stop);
        hive.Disconnect();
        Change(new HiveState(false));
    }

    public async Task TryReadingAgentsAsync(CancellationToken stop)
    {
        if (!hive.IsConnected || settings.Now.HiveAddress is not string saved)
        {
            return;
        }

        Uri address = new Uri(saved);
        try
        {
            IReadOnlyList<AgentView> found = await hive.ListAgentsAsync(stop);
            Remember(found, address);
        }
        catch (Exception problem) when (problem is HiveRefusedException or HiveUnreachableException)
        {
            Change(new HiveState(false, address.Host, problem.Message));
        }
    }

    private static async Task<IReadOnlyList<AgentView>> AskForAgentsAsync(Uri address, string key, CancellationToken stop)
    {
        try
        {
            using HiveClient client = new HiveClient(address, key);
            return await client.ListAgentsAsync(stop);
        }
        catch (ArgumentException wrong)
        {
            throw new PanelRefusedException(WithoutParameterName(wrong));
        }
    }

    private static string WithoutParameterName(ArgumentException wrong)
    {
        string suffix = $" (Parameter '{wrong.ParamName}')";
        return wrong.Message.Replace(suffix, string.Empty, StringComparison.Ordinal);
    }

    private void Remember(IReadOnlyList<AgentView> found, Uri address)
    {
        bool hasOtherAgents = !found.SequenceEqual(agents.All);
        agents.Replace(found, address);
        Change(new HiveState(true, address.Host));
        if (hasOtherAgents)
        {
            live.Tell(LiveNews.Home);
        }
    }

    private void Change(HiveState state)
    {
        if (state == State)
        {
            return;
        }

        State = state;
        live.Tell(LiveNews.Home);
    }
}
