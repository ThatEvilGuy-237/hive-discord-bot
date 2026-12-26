namespace HiveBot.Settings;

public interface IPicks
{
    IPick? Find(SettingKind kind, string id);
}
