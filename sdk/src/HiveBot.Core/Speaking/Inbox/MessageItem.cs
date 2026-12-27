using HiveBot.Channels;
using HiveBot.Listening;

namespace HiveBot.Speaking.Inbox;

public sealed record MessageItem(HeardMessage Message, ChannelSettings Settings, IRoom Room, DateTimeOffset HeardAt) : InboxItem;
