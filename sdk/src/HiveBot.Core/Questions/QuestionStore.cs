using HiveBot.Storage;

namespace HiveBot.Questions;

public sealed class QuestionStore(EngineStorage storage) : IStore
{
    private readonly StoredList<OpenQuestion> questions = new StoredList<OpenQuestion>(storage, "questions");

    public IReadOnlyList<OpenQuestion> All => questions.All;

    public async Task LoadAsync(CancellationToken stop)
    {
        await questions.LoadAsync(stop);
        await ForgetPracticeAsync(stop);
    }

    public OpenQuestion? Find(Guid id)
    {
        return All.FirstOrDefault((OpenQuestion question) => question.Id == id);
    }

    public Task SaveAsync(OpenQuestion question, CancellationToken stop)
    {
        return questions.PutAsync(question, (OpenQuestion known) => known.Id == question.Id, stop);
    }

    public Task RemoveAsync(OpenQuestion question, CancellationToken stop)
    {
        return questions.RemoveAsync((OpenQuestion known) => known.Id == question.Id, stop);
    }

    private static bool IsPractice(OpenQuestion question)
    {
        return question.Place.Kind == PlaceKind.Practice;
    }

    private Task ForgetPracticeAsync(CancellationToken stop)
    {
        bool hasPractice = All.Any(IsPractice);
        return hasPractice ? questions.RemoveAsync(IsPractice, stop) : Task.CompletedTask;
    }

}
