namespace AddisEats.Api.Services;

public sealed class CapturedClock : IClock
{
    private static long _sequence;
    public DateTime UtcNow { get; }

    public CapturedClock()
    {
        // A unique captured timestamp makes lifetime differences easy to see.
        UtcNow = DateTime.UtcNow.AddTicks(
            Interlocked.Increment(ref _sequence));
    }
}
