using HiveBot.Questions;

namespace HiveBot.Speaking.Desk;

public sealed record OldQuestionNote(OpenQuestion Question) : DeskNote;
