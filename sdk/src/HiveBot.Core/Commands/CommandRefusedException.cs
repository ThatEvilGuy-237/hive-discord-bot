namespace HiveBot.Commands;

public sealed class CommandRefusedException(string message) : RefusedException(message);
