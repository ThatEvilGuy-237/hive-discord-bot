using HiveBot.Channels;
using HiveBot.Listening;

namespace HiveBot.Speaking.Desk;

public sealed record MessageNote(HeardMessage Message, ChannelSettings Settings, IRoom Room, DateTimeOffset HeardAt) : DeskNote;
