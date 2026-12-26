namespace HiveBot.DiscordNet.Lines;

public sealed class DiscordRefusedException(string message, Exception? cause = null) : RefusedException(message, cause);
