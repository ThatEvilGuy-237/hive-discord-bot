using HiveBot.Context;
using HiveBot.Ids;

namespace HiveBot.Questions;

public sealed record AnswerRule(WhoAnswers Who, RoleId? Role = null, string? RoleName = null)
{
    public static AnswerRule Usual { get; } = new AnswerRule(WhoAnswers.TheAsker);

    public bool Allows(OpenQuestion question, Caller caller)
    {
        if (caller.LooksAfterTheServer || question.Place.Kind is PlaceKind.Private or PlaceKind.Practice)
        {
            return true;
        }

        return Who switch
        {
            WhoAnswers.Everybody => true,
            WhoAnswers.OneRole => Role is not null && caller.Roles.Contains(Role),
            _ => caller.Person.Id == question.Asker.Id,
        };
    }
}
