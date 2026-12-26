namespace HiveBot.Questions;

public sealed class QuestionBook(BotShelf shelf)
{
    private readonly ShelfList<OpenQuestion> questions = new ShelfList<OpenQuestion>(shelf, "questions");

    public IReadOnlyList<OpenQuestion> All => questions.All;

    public Task OpenAsync(CancellationToken stop)
    {
        return questions.OpenAsync(stop);
    }

    public OpenQuestion? Find(Guid id)
    {
        return All.FirstOrDefault((OpenQuestion one) => one.Id == id);
    }

    public Task SaveAsync(OpenQuestion question, CancellationToken stop)
    {
        return questions.PutAsync(question, (OpenQuestion one) => one.Id == question.Id, stop);
    }

    public Task RemoveAsync(OpenQuestion question, CancellationToken stop)
    {
        return questions.RemoveAsync((OpenQuestion one) => one.Id == question.Id, stop);
    }
}
