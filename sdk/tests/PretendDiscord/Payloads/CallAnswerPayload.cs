namespace PretendDiscord.Payloads;

public sealed record CallAnswerPayload(int Type, CallAnswerDataPayload? Data);
