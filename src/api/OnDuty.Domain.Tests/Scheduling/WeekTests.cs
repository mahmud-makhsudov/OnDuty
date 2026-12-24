using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Scheduling;

public class WeekTests
{
    [Theory]
    [InlineData("2026-11-30", "2026-11-30")]
    [InlineData("2026-12-01", "2026-11-30")]
    [InlineData("2026-12-05", "2026-11-30")]
    public void StartOf_returns_the_Monday_of_the_same_week(string date, string expectedMonday)
    {
        var monday = Week.StartOf(DateOnly.Parse(date));

        Assert.Equal(DateOnly.Parse(expectedMonday), monday);
    }

    [Fact]
    public void StartOf_returns_the_Monday_before_for_a_Sunday()
    {
        var sunday = new DateOnly(2026, 12, 6);

        var monday = Week.StartOf(sunday);

        Assert.Equal(new DateOnly(2026, 11, 30), monday);
    }

    [Fact]
    public void StartOf_works_across_a_month_boundary()
    {
        var thursday = new DateOnly(2026, 10, 1);

        var monday = Week.StartOf(thursday);

        Assert.Equal(new DateOnly(2026, 9, 28), monday);
    }

    [Fact]
    public void StartOf_works_across_a_year_boundary()
    {
        var friday = new DateOnly(2027, 1, 1);

        var monday = Week.StartOf(friday);

        Assert.Equal(new DateOnly(2026, 12, 28), monday);
    }

    [Theory]
    [InlineData("2026-11-30")]
    [InlineData("2026-12-01")]
    [InlineData("2026-12-02")]
    [InlineData("2026-12-03")]
    [InlineData("2026-12-04")]
    [InlineData("2026-12-05")]
    [InlineData("2026-12-06")]
    public void StartOf_always_returns_a_Monday_no_more_than_six_days_earlier(string date)
    {
        var day = DateOnly.Parse(date);

        var monday = Week.StartOf(day);

        Assert.Equal(DayOfWeek.Monday, monday.DayOfWeek);
        Assert.InRange(day.DayNumber - monday.DayNumber, 0, 6);
    }
}
