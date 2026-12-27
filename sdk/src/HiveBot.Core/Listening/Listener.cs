using HiveBot.Channels;
using HiveBot.Speaking;

namespace HiveBot.Listening;

public sealed class Listener(OptedOutPeople optedOut, DeskRoom desks)
{
    public void Hear(HeardMessage message, ChannelSettings settings, IRoom room)
    {
        if (settings.IsOn && MayHear(message, settings))
        {
            desks.Of(message.Place).Hear(message, settings, room);
        }
    }

    private bool MayHear(HeardMessage message, ChannelSettings settings)
    {
        if (message.IsForTheAgent)
        {
            return true;
        }

        bool wantsToBeLeftAlone = optedOut.Has(message.From.Id);
        bool hearsEverybody = settings.Hears || settings.Way == SpeakWay.Always;
        return hearsEverybody && !wantsToBeLeftAlone;
    }
}
