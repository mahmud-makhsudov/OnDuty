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

    [Fact]
    public void Remove_takes_the_shift_out_of_the_draft()
    {
        var draft = CreateDraft();
        var monday = ShiftOn(_monday);
        var tuesday = ShiftOn(_monday.AddDays(1));
        draft.Add(monday);
        draft.Add(tuesday);

        draft.Remove(monday.Id);

        Assert.Equal(tuesday, Assert.Single(draft.Shifts));
    }

    [Fact]
    public void Remove_of_the_last_shift_leaves_an_empty_draft()
    {
        var draft = CreateDraft();
        var shift = ShiftOn(_monday);
        draft.Add(shift);

        draft.Remove(shift.Id);

        Assert.Empty(draft.Shifts);
    }

    [Fact]
    public void Remove_rejects_an_unknown_shift()
    {
        var draft = CreateDraft();
        var shift = ShiftOn(_monday);
        draft.Add(shift);

        var exception = Assert.Throws<ArgumentException>(() => draft.Remove(Guid.NewGuid()));

        Assert.Equal("draftShiftId", exception.ParamName);
        Assert.Equal(shift, Assert.Single(draft.Shifts));
    }

    [Fact]
    public void A_published_shift_can_be_added_again_after_its_copy_is_removed()
    {
        var sourceShiftId = Guid.NewGuid();
        var draft = CreateDraft();
        var firstCopy = ShiftOn(_monday, sourceShiftId);
        var secondCopy = ShiftOn(_monday, sourceShiftId);
        draft.Add(firstCopy);
        draft.Remove(firstCopy.Id);

        draft.Add(secondCopy);

        Assert.Equal(secondCopy, Assert.Single(draft.Shifts));
    }

    [Fact]
    public void Reschedule_moves_the_shift_within_the_week()
    {
        var draft = CreateDraft();
        var shift = ShiftOn(_monday);
        draft.Add(shift);

        draft.Reschedule(shift.Id, _monday.AddDays(6), new TimeOnly(10, 0), new TimeOnly(18, 0));

        Assert.Equal(_monday.AddDays(6), shift.Date);
        Assert.Equal(new TimeOnly(10, 0), shift.Start);
        Assert.Equal(new TimeOnly(18, 0), shift.End);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(7)]
    public void Reschedule_rejects_a_date_outside_the_week_and_keeps_the_old_one(int daysAfterMonday)
    {
        var draft = CreateDraft();
        var shift = ShiftOn(_monday);
        draft.Add(shift);

        var exception = Assert.Throws<ArgumentException>(
            () => draft.Reschedule(shift.Id, _monday.AddDays(daysAfterMonday), new TimeOnly(10, 0), new TimeOnly(18, 0)));

        Assert.Equal("date", exception.ParamName);
        AssertNotMoved(shift);
    }

    [Fact]
    public void Reschedule_rejects_an_end_before_the_start_and_keeps_the_old_times()
    {
        var draft = CreateDraft();
        var shift = ShiftOn(_monday);
        draft.Add(shift);

        var exception = Assert.Throws<ArgumentException>(
            () => draft.Reschedule(shift.Id, _monday.AddDays(1), new TimeOnly(18, 0), new TimeOnly(10, 0)));

        Assert.Equal("end", exception.ParamName);
        AssertNotMoved(shift);
    }

    [Fact]
    public void Reschedule_rejects_an_unknown_shift()
    {
        var draft = CreateDraft();
        var shift = ShiftOn(_monday);
        draft.Add(shift);

        var exception = Assert.Throws<ArgumentException>(
            () => draft.Reschedule(Guid.NewGuid(), _monday.AddDays(1), new TimeOnly(10, 0), new TimeOnly(18, 0)));

        Assert.Equal("draftShiftId", exception.ParamName);
        AssertNotMoved(shift);
    }

    [Fact]
    public void Reassign_changes_only_the_manager()
    {
        var sourceShiftId = Guid.NewGuid();
        var newManagerId = Guid.NewGuid();
        var draft = CreateDraft();
        var shift = ShiftOn(_monday, sourceShiftId);
        draft.Add(shift);

        draft.Reassign(shift.Id, newManagerId);

        Assert.Equal(newManagerId, shift.ManagerId);
        Assert.Equal(sourceShiftId, shift.SourceShiftId);
        AssertNotMoved(shift);
    }

    [Fact]
    public void Reassign_rejects_a_missing_manager_and_keeps_the_old_one()
    {
        var draft = CreateDraft();
        var shift = ShiftOn(_monday);
        draft.Add(shift);

        var exception = Assert.Throws<ArgumentException>(() => draft.Reassign(shift.Id, Guid.Empty));

        Assert.Equal("managerId", exception.ParamName);
        Assert.Equal(_managerId, shift.ManagerId);
    }

    [Fact]
    public void Reassign_rejects_an_unknown_shift()
    {
        var draft = CreateDraft();
        var shift = ShiftOn(_monday);
        draft.Add(shift);

        var exception = Assert.Throws<ArgumentException>(() => draft.Reassign(Guid.NewGuid(), Guid.NewGuid()));

        Assert.Equal("draftShiftId", exception.ParamName);
        Assert.Equal(_managerId, shift.ManagerId);
    }

    private static ScheduleDraft CreateDraft() => new(_restaurantId, _monday);

    private static DraftShift ShiftOn(DateOnly date, Guid? sourceShiftId = null) =>
        new(sourceShiftId, _managerId, _restaurantId, date, new TimeOnly(9, 0), new TimeOnly(17, 0));

    private static void AssertNotMoved(DraftShift shift)
    {
        Assert.Equal(_monday, shift.Date);
        Assert.Equal(new TimeOnly(9, 0), shift.Start);
        Assert.Equal(new TimeOnly(17, 0), shift.End);
    }
}
