using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Scheduling;

public class ShiftTests
{
    private static readonly Guid _managerId = Guid.NewGuid();
    private static readonly Guid _restaurantId = Guid.NewGuid();
    private static readonly DateOnly _date = new(2026, 12, 1);

    [Fact]
    public void Constructor_keeps_the_values_of_a_valid_shift()
    {
        var start = new TimeOnly(9, 0);
        var end = new TimeOnly(17, 0);

        var shift = new Shift(_managerId, _restaurantId, _date, start, end);

        Assert.NotEqual(Guid.Empty, shift.Id);
        Assert.Equal(_managerId, shift.ManagerId);
        Assert.Equal(_restaurantId, shift.RestaurantId);
        Assert.Equal(_date, shift.Date);
        Assert.Equal(start, shift.Start);
        Assert.Equal(end, shift.End);
    }

    [Fact]
    public void Constructor_rejects_a_missing_manager()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Shift(Guid.Empty, _restaurantId, _date, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        Assert.Equal("managerId", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_a_missing_restaurant()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Shift(_managerId, Guid.Empty, _date, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        Assert.Equal("restaurantId", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_end_equal_to_start()
    {
        var time = new TimeOnly(9, 0);

        var exception = Assert.Throws<ArgumentException>(
            () => new Shift(_managerId, _restaurantId, _date, time, time));

        Assert.Equal("end", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_end_before_start()
    {
        var start = new TimeOnly(17, 0);
        var end = new TimeOnly(9, 0);

        var exception = Assert.Throws<ArgumentException>(
            () => new Shift(_managerId, _restaurantId, _date, start, end));

        Assert.Equal("end", exception.ParamName);
    }
    [Fact]
    public void ApplyEdit_takes_over_the_new_values_and_keeps_the_id()
    {
        var shift = CreateShift();
        var originalId = shift.Id;
        var newManagerId = Guid.NewGuid();
        var newDate = _date.AddDays(1);
        var edit = new DraftShift(shift.Id, newManagerId, _restaurantId, newDate, new TimeOnly(10, 0), new TimeOnly(18, 0));

        shift.ApplyEdit(edit);

        Assert.Equal(originalId, shift.Id);
        Assert.Equal(newManagerId, shift.ManagerId);
        Assert.Equal(_restaurantId, shift.RestaurantId);
        Assert.Equal(newDate, shift.Date);
        Assert.Equal(new TimeOnly(10, 0), shift.Start);
        Assert.Equal(new TimeOnly(18, 0), shift.End);
    }

    [Fact]
    public void ApplyEdit_rejects_a_copy_of_another_shift()
    {
        var shift = CreateShift();

        AssertEditRejected(shift, CreateDraftShift(sourceShiftId: Guid.NewGuid(), _restaurantId));
    }

    [Fact]
    public void ApplyEdit_rejects_a_new_draft_shift_without_a_source()
    {
        var shift = CreateShift();

        AssertEditRejected(shift, CreateDraftShift(sourceShiftId: null, _restaurantId));
    }

    [Fact]
    public void ApplyEdit_rejects_a_draft_shift_of_another_restaurant()
    {
        var shift = CreateShift();

        AssertEditRejected(shift, CreateDraftShift(shift.Id, restaurantId: Guid.NewGuid()));
    }

    [Fact]
    public void ApplyEdit_rejects_a_missing_edit()
    {
        var shift = CreateShift();

        Assert.Throws<ArgumentNullException>(() => shift.ApplyEdit(null!));
    }

    [Fact]
    public void FromDraft_creates_a_shift_with_the_values_of_the_draft_shift()
    {
        var draftShift = CreateDraftShift(sourceShiftId: null, _restaurantId);

        var shift = Shift.FromDraft(draftShift);

        Assert.NotEqual(Guid.Empty, shift.Id);
        Assert.NotEqual(draftShift.Id, shift.Id);
        Assert.Equal(draftShift.ManagerId, shift.ManagerId);
        Assert.Equal(draftShift.RestaurantId, shift.RestaurantId);
        Assert.Equal(draftShift.Date, shift.Date);
        Assert.Equal(draftShift.Start, shift.Start);
        Assert.Equal(draftShift.End, shift.End);
    }

    [Fact]
    public void FromDraft_accepts_a_draft_shift_whose_source_no_longer_exists()
    {
        var sourceShiftId = Guid.NewGuid();

        var shift = Shift.FromDraft(CreateDraftShift(sourceShiftId, _restaurantId));

        Assert.NotEqual(sourceShiftId, shift.Id);
    }

    [Fact]
    public void FromDraft_rejects_a_missing_draft_shift()
    {
        Assert.Throws<ArgumentNullException>(() => Shift.FromDraft(null!));
    }

    private static Shift CreateShift() =>
        new(_managerId, _restaurantId, _date, new TimeOnly(9, 0), new TimeOnly(17, 0));

    private static DraftShift CreateDraftShift(Guid? sourceShiftId, Guid restaurantId) =>
        new(sourceShiftId, Guid.NewGuid(), restaurantId, _date.AddDays(1), new TimeOnly(10, 0), new TimeOnly(18, 0));

    private static void AssertEditRejected(Shift shift, DraftShift edit)
    {
        var exception = Assert.Throws<ArgumentException>(() => shift.ApplyEdit(edit));

        Assert.Equal("edit", exception.ParamName);
        Assert.Equal(_managerId, shift.ManagerId);
        Assert.Equal(_restaurantId, shift.RestaurantId);
        Assert.Equal(_date, shift.Date);
        Assert.Equal(new TimeOnly(9, 0), shift.Start);
        Assert.Equal(new TimeOnly(17, 0), shift.End);
    }
}
