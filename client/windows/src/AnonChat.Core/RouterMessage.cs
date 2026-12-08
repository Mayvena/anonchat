namespace AnonChat.Core;

public sealed record RouterMessage(
    string Id,
    string From,
    string To,
    string Body,
    long SentAt);
