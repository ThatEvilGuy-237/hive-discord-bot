namespace HiveBot.Settings;

public interface IPickFinder
{
    IPickable? Find(SettingKind kind, string id);
}
