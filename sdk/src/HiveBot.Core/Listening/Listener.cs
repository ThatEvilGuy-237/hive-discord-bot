using HiveBot.Channels;
using HiveBot.Speaking;

namespace HiveBot.Listening;

public sealed class Listener(LeftOutBook leftOut, DeskRoom desks)
{
    public void Hear(HeardMessage message, ChannelSettings settings, IRoom room)
    {
        if (!settings.IsOn)
        {
            return;
        }

        if (message.IsForTheAgent || (!leftOut.Has(message.From.Id) && (settings.Hears || settings.Way == SpeakWay.Always)))
        {
            desks.Of(message.Place).Hear(message, settings, room);
        }
    }
}
