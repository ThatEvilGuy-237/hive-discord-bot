namespace PretendDiscord.Payloads;

public sealed record RolePayload(
    string Id, string Name, int Color, RoleColorsPayload Colors, bool Hoist, int Position, string Permissions, bool Managed, bool Mentionable, int Flags, RoleTagsPayload? Tags);
