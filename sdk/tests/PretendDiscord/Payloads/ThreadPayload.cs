namespace PretendDiscord.Payloads;

public sealed record ThreadPayload(bool Archived, int AutoArchiveDuration, string ArchiveTimestamp, bool Locked);
