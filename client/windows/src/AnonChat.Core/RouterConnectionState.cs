namespace AnonChat.Core;

public enum RouterConnectionState
{
    Connecting,
    Connected,
    Degraded,
    Reconnecting,
    Failed,
    Disconnected
}
