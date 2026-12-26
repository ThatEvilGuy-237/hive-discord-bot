namespace HiveBot.Hive;

public sealed class NoHiveException() : RefusedException("The bot has no key for a Hive yet.");
