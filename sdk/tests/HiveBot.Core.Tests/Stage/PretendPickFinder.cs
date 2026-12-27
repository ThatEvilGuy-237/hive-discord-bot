using HiveBot.Settings;

namespace HiveBot.Tests.Stage;

public sealed class PretendPickFinder : IPickFinder
{
    public List<IPickable> Known { get; } = [TestBot.Attic, new Role(TestBot.Cooks, "Cooks"), new Agent(TestBot.Raven, "Old raven")];

    public IPickable? Find(SettingKind kind, string id)
    {
        return Known.FirstOrDefault((IPickable pick) => pick.Id == id && kind == KindOf(pick));
    }

    private static SettingKind KindOf(IPickable pick)
    {
        return pick is Place ? SettingKind.Channel : pick is Role ? SettingKind.Role : SettingKind.Agent;
    }
}
