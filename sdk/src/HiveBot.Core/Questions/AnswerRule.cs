namespace HiveBot.Questions;

public sealed record AnswerRule(WhoAnswers Who, string? Role = null, string? RoleName = null)
{
    public static AnswerRule Usual { get; } = new AnswerRule(WhoAnswers.TheAsker);

    public bool Allows(OpenQuestion question, Presser presser)
    {
        if (presser.LooksAfterTheServer || question.Place.Kind is PlaceKind.Private or PlaceKind.Practice)
        {
            return true;
        }

        return Who switch
        {
            WhoAnswers.Everybody => true,
            WhoAnswers.OneRole => Role is not null && presser.Roles.Contains(Role),
            _ => presser.Person.Id == question.Asker.Id,
        };
    }
}
