using HiveBot.Storage;

namespace HiveBot.Commands;

public sealed class CommandRuleStore(EngineStorage storage) : IStore, IChanges
{
    private readonly StoredList<CommandRule> rules = new StoredList<CommandRule>(storage, "commands");

    public event Action? Changed;

    public Task LoadAsync(CancellationToken stop)
    {
        return rules.LoadAsync(stop);
    }

    public CommandRule Of(CommandInfo command)
    {
        CommandRule usual = new CommandRule(command.Name) with { Who = command.Who };
        if (command.IsAlwaysThere)
        {
            return usual;
        }

        return rules.All.FirstOrDefault((CommandRule rule) => rule.Name == command.Name) ?? usual;
    }

    public async Task SaveAsync(CommandRule rule, CancellationToken stop)
    {
        await rules.PutAsync(rule, (CommandRule known) => known.Name == rule.Name, stop);
        Changed?.Invoke();
    }
}
