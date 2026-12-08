using System.Text.Json;
using AnonChat.Core;

namespace AnonChat.Core.Tests;

public sealed class RouterEnvelopeCodecTests
{
    [Fact]
    public void ParsesSessionEnvelope()
    {
        const string json = """{"type":"session","payload":{"user_id":"user-1","credential":"secret"}}""";

        Assert.True(RouterEnvelopeCodec.TryParseSession(json, out RouterSession? session));
        Assert.Equal("user-1", session!.UserId);
        Assert.Equal("secret", session.Credential);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"type\":\"message\",\"payload\":{}}")]
    [InlineData("{\"type\":\"session\",\"payload\":{\"user_id\":\"u\"}}")]
    public void RejectsMalformedOrUnexpectedEnvelopes(string json)
    {
        Assert.False(RouterEnvelopeCodec.TryParseSession(json, out _));
        Assert.False(RouterEnvelopeCodec.TryParseMessage(json, out _));
    }

    [Fact]
    public void ParsesMessageEnvelopeAndTimestamp()
    {
        const string json = """{"type":"message","payload":{"id":"m1","from":"sender","to":"receiver","body":"hello","sent_at":1700000000}}""";

        Assert.True(RouterEnvelopeCodec.TryParseMessage(json, out RouterMessage? message));
        Assert.Equal("m1", message!.Id);
        Assert.Equal("sender", message.From);
        Assert.Equal("receiver", message.To);
        Assert.Equal("hello", message.Body);
        Assert.Equal(1700000000, message.SentAt);
    }

    [Fact]
    public void MissingMessageTimestampUsesCurrentUnixTime()
    {
        const string json = """{"type":"message","payload":{"id":"m1","from":"sender","to":"receiver","body":"hello"}}""";

        Assert.True(RouterEnvelopeCodec.TryParseMessage(json, out RouterMessage? message));
        Assert.InRange(message!.SentAt, DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 2, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
    }

    [Fact]
    public void RejectsFramesOverRouterLimit()
    {
        string oversizedFrame = new string('x', RouterEnvelopeCodec.MaximumFrameBytes + 1);

        Assert.False(RouterEnvelopeCodec.TryParseMessage(oversizedFrame, out _));
    }

    [Fact]
    public void SerializesOutgoingRouterMessageWithTrimmedRecipient()
    {
        string json = RouterEnvelopeCodec.SerializeOutgoingMessage("m1", " receiver ", "hello");
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement payload = document.RootElement;

        Assert.Equal(3, payload.EnumerateObject().Count());
        Assert.Equal("m1", payload.GetProperty("id").GetString());
        Assert.Equal("receiver", payload.GetProperty("to").GetString());
        Assert.Equal("hello", payload.GetProperty("body").GetString());
    }

    [Fact]
    public void RejectsOversizedOutgoingMessageBody()
    {
        string body = new('x', RouterEnvelopeCodec.MaximumBodyCharacters + 1);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RouterEnvelopeCodec.SerializeOutgoingMessage("m1", "receiver", body));
    }

    [Fact]
    public void UsesCappedExponentialReconnectDelay()
    {
        Assert.Equal(TimeSpan.FromMilliseconds(500), RouterReconnectDelay.ForAttempt(0));
        Assert.Equal(TimeSpan.FromMilliseconds(1000), RouterReconnectDelay.ForAttempt(1));
        Assert.Equal(TimeSpan.FromMilliseconds(15_000), RouterReconnectDelay.ForAttempt(8));
    }

    [Fact]
    public void RejectsNegativeReconnectAttempt()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RouterReconnectDelay.ForAttempt(-1));
    }
}
