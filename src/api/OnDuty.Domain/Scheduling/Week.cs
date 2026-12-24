namespace OnDuty.Domain.Scheduling;

public static class Week
{
    public static DateOnly StartOf(DateOnly date)
    {
        var daysSinceMonday = date.DayOfWeek == DayOfWeek.Sunday
            ? 6
            : (int)date.DayOfWeek - (int)DayOfWeek.Monday;

        return date.AddDays(-daysSinceMonday);
    }
}
