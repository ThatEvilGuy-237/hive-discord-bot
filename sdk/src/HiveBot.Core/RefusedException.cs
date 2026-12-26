namespace HiveBot;

public abstract class RefusedException(string message, Exception? cause = null) : Exception(message, cause);
