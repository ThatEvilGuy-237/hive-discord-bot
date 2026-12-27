using HiveBot.Questions;

namespace HiveBot.Speaking.Inbox;

public sealed record OpenQuestionItem(OpenQuestion Question) : InboxItem;
