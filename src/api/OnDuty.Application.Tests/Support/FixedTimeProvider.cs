namespace OnDuty.Application.Tests.Support;

/// <summary>A clock that always shows the same moment.</summary>
public class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now.ToUniversalTime();
}
