namespace AnonChat.Core;

public static class RouterReconnectDelay
{
    private const int InitialDelayMilliseconds = 500;
    private const int MaximumDelayMilliseconds = 15_000;

    public static TimeSpan ForAttempt(int attempt)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(attempt);

        double delay = InitialDelayMilliseconds * Math.Pow(2, attempt);
        return TimeSpan.FromMilliseconds(Math.Min(delay, MaximumDelayMilliseconds));
    }
}
