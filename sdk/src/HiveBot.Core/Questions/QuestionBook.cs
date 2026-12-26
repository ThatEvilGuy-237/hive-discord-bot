namespace HiveBot.Questions;

public sealed class QuestionBook(BotShelf shelf)
{
    private const string Name = "questions";

    private IReadOnlyList<OpenQuestion> all = [];

    public IReadOnlyList<OpenQuestion> All => all;

    public async Task OpenAsync(CancellationToken stop)
    {
        all = await shelf.ReadAsync<List<OpenQuestion>>(Name, stop) ?? [];
    }

    public OpenQuestion? Find(Guid id)
    {
        return all.FirstOrDefault((OpenQuestion one) => one.Id == id);
    }

    public Task AddAsync(OpenQuestion question, CancellationToken stop)
    {
        return ChangeAsync((List<OpenQuestion> open) => open.Add(question), stop);
    }

    public Task ChangeAsync(OpenQuestion question, CancellationToken stop)
    {
        return ChangeAsync((List<OpenQuestion> open) =>
        {
            int at = open.FindIndex((OpenQuestion one) => one.Id == question.Id);
            if (at >= 0)
            {
                open[at] = question;
            }
        }, stop);
    }

    public Task RemoveAsync(OpenQuestion question, CancellationToken stop)
    {
        return ChangeAsync((List<OpenQuestion> open) => open.RemoveAll((OpenQuestion one) => one.Id == question.Id), stop);
    }

    private async Task ChangeAsync(Action<List<OpenQuestion>> change, CancellationToken stop)
    {
        all = await shelf.ChangeAsync<List<OpenQuestion>>(Name, (List<OpenQuestion>? open) =>
        {
            List<OpenQuestion> next = [.. open ?? []];
            change(next);
            return next;
        }, stop);
    }
}
