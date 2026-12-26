namespace PretendDiscord.Payloads;

public sealed record SessionLimitPayload(int Total, int Remaining, int ResetAfter, int MaxConcurrency);
