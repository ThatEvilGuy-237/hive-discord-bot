namespace HiveBot.DiscordNet.Lines;

public sealed class DiscordRefusedException(string message, Exception? cause = null) : Exception(message, cause);
