namespace HiveBot.Ids;

public interface ITextId<TSelf> where TSelf : class, ITextId<TSelf>
{
    string Text { get; }

    static abstract TSelf Of(string text);
}
