using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AnonChat.Core;

public static class RouterEnvelopeCodec
{
    public const int MaximumFrameBytes = 64 * 1024;
    public const int MaximumBodyCharacters = 8192;

    internal static bool TryParseSession(string? raw, out RouterSession? session)
    {
        session = null;
        if (!IsValidFrame(raw))
        {
            return false;
        }

        try
        {
            using JsonDocument document = JsonDocument.Parse(raw!);
            JsonElement root = document.RootElement;
            if (!HasEnvelope(root, "session", out JsonElement payload) ||
                !TryGetNonEmptyString(payload, "user_id", out string userId) ||
                !TryGetNonEmptyString(payload, "credential", out string credential))
            {
                return false;
            }

            session = new RouterSession(userId, credential);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static bool TryParseMessage(string? raw, out RouterMessage? message)
    {
        message = null;
        if (!IsValidFrame(raw))
        {
            return false;
        }

        try
        {
            using JsonDocument document = JsonDocument.Parse(raw!);
            JsonElement root = document.RootElement;
            if (!HasEnvelope(root, "message", out JsonElement payload) ||
                !TryGetNonEmptyString(payload, "id", out string id) ||
                !TryGetNonEmptyString(payload, "from", out string from) ||
                !TryGetNonEmptyString(payload, "to", out string to) ||
                !TryGetString(payload, "body", out string body))
            {
                return false;
            }

            long sentAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (payload.TryGetProperty("sent_at", out JsonElement sentAtElement) &&
                sentAtElement.ValueKind == JsonValueKind.Number &&
                sentAtElement.TryGetInt64(out long parsedSentAt))
            {
                sentAt = parsedSentAt;
            }

            message = new RouterMessage(id, from, to, body, sentAt);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static string SerializeOutgoingMessage(string id, string to, string body)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(to);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(body.Length, MaximumBodyCharacters);

        var payload = new OutgoingMessage(id, to.Trim(), body);
        string json = JsonSerializer.Serialize(payload);
        if (Encoding.UTF8.GetByteCount(json) > MaximumFrameBytes)
        {
            throw new ArgumentOutOfRangeException(nameof(body), "The serialized message exceeds the router frame limit.");
        }

        return json;
    }

    private static bool IsValidFrame(string? raw) =>
        raw is not null && Encoding.UTF8.GetByteCount(raw) <= MaximumFrameBytes;

    private static bool HasEnvelope(JsonElement root, string type, out JsonElement payload)
    {
        payload = default;
        return root.ValueKind == JsonValueKind.Object &&
               root.TryGetProperty("type", out JsonElement typeElement) &&
               typeElement.ValueKind == JsonValueKind.String &&
               typeElement.GetString() == type &&
               root.TryGetProperty("payload", out payload) &&
               payload.ValueKind == JsonValueKind.Object;
    }

    private static bool TryGetNonEmptyString(JsonElement payload, string propertyName, out string value)
    {
        if (TryGetString(payload, propertyName, out value) && !string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        value = string.Empty;
        return false;
    }

    private static bool TryGetString(JsonElement payload, string propertyName, out string value)
    {
        if (payload.TryGetProperty(propertyName, out JsonElement element) &&
            element.ValueKind == JsonValueKind.String)
        {
            value = element.GetString()!;
            return true;
        }

        value = string.Empty;
        return false;
    }

    private sealed record OutgoingMessage(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("to")] string To,
        [property: JsonPropertyName("body")] string Body);
}
