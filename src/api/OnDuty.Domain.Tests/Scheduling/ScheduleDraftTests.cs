using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Scheduling;

public class ScheduleDraftTests
{
    private static readonly Guid _restaurantId = Guid.NewGuid();
    private static readonly Guid _managerId = Guid.NewGuid();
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
    [Fact]
    public void Add_puts_the_shift_in_the_draft()
    {
        var draft = CreateDraft();
        var shift = ShiftOn(_monday);

        draft.Add(shift);

        Assert.Equal(shift, Assert.Single(draft.Shifts));
    }

    [Fact]
    public void Add_rejects_a_missing_shift()
    {
        var draft = CreateDraft();

        Assert.Throws<ArgumentNullException>(() => draft.Add(null!));
    }

    [Fact]
    public void Add_rejects_a_shift_of_another_restaurant()
    {
        var draft = CreateDraft();
        var shift = new DraftShift(null, _managerId, Guid.NewGuid(), _monday, new TimeOnly(9, 0), new TimeOnly(17, 0));

        var exception = Assert.Throws<ArgumentException>(() => draft.Add(shift));

        Assert.Equal("shift", exception.ParamName);
        Assert.Empty(draft.Shifts);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(6)]
    public void Add_accepts_a_shift_on_any_day_from_Monday_to_Sunday(int daysAfterMonday)
    {
        var draft = CreateDraft();

        draft.Add(ShiftOn(_monday.AddDays(daysAfterMonday)));

        Assert.Single(draft.Shifts);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(7)]
    public void Add_rejects_a_shift_outside_the_week(int daysAfterMonday)
    {
        var draft = CreateDraft();

        var exception = Assert.Throws<ArgumentException>(() => draft.Add(ShiftOn(_monday.AddDays(daysAfterMonday))));

        Assert.Equal("shift", exception.ParamName);
        Assert.Empty(draft.Shifts);
    }

    [Fact]
    public void Add_rejects_a_second_shift_with_the_same_source()
    {
        var sourceShiftId = Guid.NewGuid();
        var draft = CreateDraft();
        var first = ShiftOn(_monday, sourceShiftId);
        draft.Add(first);

        var exception = Assert.Throws<ArgumentException>(() => draft.Add(ShiftOn(_monday.AddDays(1), sourceShiftId)));

        Assert.Equal("shift", exception.ParamName);
        Assert.Equal(first, Assert.Single(draft.Shifts));
    }

    [Fact]
    public void Add_accepts_shifts_with_different_sources()
    {
        var draft = CreateDraft();

        draft.Add(ShiftOn(_monday, Guid.NewGuid()));
        draft.Add(ShiftOn(_monday.AddDays(1), Guid.NewGuid()));

        Assert.Equal(2, draft.Shifts.Count);
    }

    [Fact]
    public void Add_accepts_several_new_shifts_without_a_source()
    {
        var draft = CreateDraft();

        draft.Add(ShiftOn(_monday));
        draft.Add(ShiftOn(_monday.AddDays(1)));

        Assert.Equal(2, draft.Shifts.Count);
    }

    [Fact]
    public void Add_accepts_overlapping_shifts()
    {
        var draft = CreateDraft();

        draft.Add(ShiftOn(_monday));
        draft.Add(ShiftOn(_monday));

        Assert.Equal(2, draft.Shifts.Count);
    }

    private static ScheduleDraft CreateDraft() => new(_restaurantId, _monday);

    private static DraftShift ShiftOn(DateOnly date, Guid? sourceShiftId = null) =>
        new(sourceShiftId, _managerId, _restaurantId, date, new TimeOnly(9, 0), new TimeOnly(17, 0));
}
