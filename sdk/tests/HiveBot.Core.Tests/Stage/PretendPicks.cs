using HiveBot.Settings;

namespace HiveBot.Tests.Stage;

public sealed class PretendPicks : IPickFinder
{
    public List<IPickable> Known { get; } = [TestBot.Attic, new Role(TestBot.Cooks, "Cooks"), new Agent(TestBot.Raven, "Old raven")];

    public IPickable? Find(SettingKind kind, string id)
    {
        return Known.FirstOrDefault((IPickable one) => one.Id == id && kind == KindOf(one));
    }

    private static SettingKind KindOf(IPickable one)
    {
        return one is Place ? SettingKind.Channel : one is Role ? SettingKind.Role : SettingKind.Agent;
    }
}
