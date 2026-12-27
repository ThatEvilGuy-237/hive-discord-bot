namespace HiveBot.DiscordNet.Connection;

public sealed class DiscordRefusedException(string message, Exception? cause = null) : RefusedException(message, cause);
