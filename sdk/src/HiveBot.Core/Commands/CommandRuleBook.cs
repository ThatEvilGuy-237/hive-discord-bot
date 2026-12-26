namespace HiveBot.Commands;

public sealed class CommandRuleBook(EngineShelf shelf) : IBook, IChanges
{
    private readonly ShelfList<CommandRule> rules = new ShelfList<CommandRule>(shelf, "commands");

    public event Action? Changed;

    public Task OpenAsync(CancellationToken stop)
    {
        return rules.OpenAsync(stop);
    }

    public CommandRule Of(OwnCommand command)
    {
        CommandRule usual = new CommandRule(command.Name) with { Who = command.Who };
        return command.IsAlwaysThere ? usual : rules.All.FirstOrDefault((CommandRule one) => one.Name == command.Name) ?? usual;
    }

    public async Task SaveAsync(CommandRule rule, CancellationToken stop)
    {
        await rules.PutAsync(rule, (CommandRule one) => one.Name == rule.Name, stop);
        Changed?.Invoke();
    }
}
