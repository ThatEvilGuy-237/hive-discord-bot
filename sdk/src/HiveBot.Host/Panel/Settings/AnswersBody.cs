using HiveBot.Ids;
using HiveBot.Questions;

namespace HiveBot.Host.Panel.Settings;

public sealed record AnswersBody(WhoAnswers Who, RoleId? Role);
