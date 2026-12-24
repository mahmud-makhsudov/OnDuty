using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Scheduling;

public class ScheduleDraftTests
{
    private static readonly Guid _restaurantId = Guid.NewGuid();
    private static readonly DateOnly _monday = new(2026, 11, 30);

    [Fact]
    public void Constructor_keeps_the_values_of_a_valid_draft()
    {
        var draft = new ScheduleDraft(_restaurantId, _monday);

        Assert.NotEqual(Guid.Empty, draft.Id);
        Assert.Equal(_restaurantId, draft.RestaurantId);
        Assert.Equal(_monday, draft.WeekStart);
    }

    [Fact]
    public void A_new_draft_has_no_shifts()
    {
        var draft = new ScheduleDraft(_restaurantId, _monday);

        Assert.Empty(draft.Shifts);
    }

    [Fact]
    public void Constructor_rejects_a_missing_restaurant()
    {
        var exception = Assert.Throws<ArgumentException>(() => new ScheduleDraft(Guid.Empty, _monday));

        Assert.Equal("restaurantId", exception.ParamName);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    public void Constructor_rejects_a_week_start_that_is_not_a_Monday(int daysAfterMonday)
    {
        var notMonday = _monday.AddDays(daysAfterMonday);

        var exception = Assert.Throws<ArgumentException>(() => new ScheduleDraft(_restaurantId, notMonday));

        Assert.Equal("weekStart", exception.ParamName);
    }
}
