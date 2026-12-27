using HiveBot.Questions;

namespace HiveBot.Speaking.Inbox;

public sealed record ReplyItem(QuestionReply Reply) : InboxItem;
