using HiveBot.Settings;

namespace HiveBot.Tests.Stage;

public sealed class PretendPicks : IPicks
{
    public List<IPick> Known { get; } = [TestBot.Attic, new Role("9", "Cooks"), new Agent("raven", "Old raven")];

    public IPick? Find(SettingKind kind, string id)
    {
        return Known.FirstOrDefault((IPick one) => one.Id == id && kind == KindOf(one));
    }

    private static SettingKind KindOf(IPick one)
    {
        return one is Place ? SettingKind.Channel : one is Role ? SettingKind.Role : SettingKind.Agent;
    }
}
