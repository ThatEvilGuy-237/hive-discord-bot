namespace PretendDiscord.Payloads;

public sealed record MessagePayload(
    string Id,
    string ChannelId,
    int Type,
    string Content,
    string Timestamp,
    UserPayload Author,
    IReadOnlyList<UserPayload> Mentions,
    IReadOnlyList<FilePayload> Attachments,
    IReadOnlyList<RowPayload> Components,
    bool Tts = false,
    bool Pinned = false,
    bool MentionEveryone = false,
    int Flags = 0,
    string? GuildId = null,
    MemberPayload? Member = null,
    string? WebhookId = null,
    ReferencePayload? MessageReference = null,
    MessagePayload? ReferencedMessage = null);
