namespace HiveBot.Questions;

public sealed record Presser(Person Person, bool LooksAfterTheServer, IReadOnlyList<string> Roles);
