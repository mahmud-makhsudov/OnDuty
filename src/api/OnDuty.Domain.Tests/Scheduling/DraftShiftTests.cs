using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Scheduling;

public class DraftShiftTests
{
    private static readonly Guid _managerId = Guid.NewGuid();
    private static readonly Guid _restaurantId = Guid.NewGuid();
    private static readonly DateOnly _tuesday = new(2026, 12, 1);
    private static readonly DateOnly _wednesday = new(2026, 12, 2);

    [Fact]
    public void Constructor_keeps_the_values_of_a_valid_draft_shift()
    {
        var sourceShiftId = Guid.NewGuid();

        var draft = new DraftShift(sourceShiftId, _managerId, _restaurantId, _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0));

        Assert.NotEqual(Guid.Empty, draft.Id);
        Assert.Equal(sourceShiftId, draft.SourceShiftId);
        Assert.Equal(_managerId, draft.ManagerId);
        Assert.Equal(_restaurantId, draft.RestaurantId);
        Assert.Equal(_tuesday, draft.Date);
        Assert.Equal(new TimeOnly(9, 0), draft.Start);
        Assert.Equal(new TimeOnly(17, 0), draft.End);
    }

    [Fact]
    public void A_new_draft_shift_has_no_source()
    {
        var draft = CreateDraft(sourceShiftId: null);

        Assert.Null(draft.SourceShiftId);
    }

    [Fact]
    public void Constructor_rejects_an_empty_source_shift_id()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new DraftShift(Guid.Empty, _managerId, _restaurantId, _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        Assert.Equal("sourceShiftId", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_a_missing_manager()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new DraftShift(null, Guid.Empty, _restaurantId, _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        Assert.Equal("managerId", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_a_missing_restaurant()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new DraftShift(null, _managerId, Guid.Empty, _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        Assert.Equal("restaurantId", exception.ParamName);
    }

    [Theory]
    [InlineData(9, 0, 9, 0)]
    [InlineData(17, 0, 9, 0)]
    public void Constructor_rejects_a_shift_that_does_not_end_after_it_starts(int startHour, int startMinute, int endHour, int endMinute)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new DraftShift(null, _managerId, _restaurantId, _tuesday, new TimeOnly(startHour, startMinute), new TimeOnly(endHour, endMinute)));

        Assert.Equal("end", exception.ParamName);
    }

    [Fact]
    public void CopyOf_copies_a_published_shift_and_points_back_to_it()
    {
        var published = new Shift(_managerId, _restaurantId, _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0));

        var draft = DraftShift.CopyOf(published);

        Assert.Equal(published.Id, draft.SourceShiftId);
        Assert.NotEqual(published.Id, draft.Id);
        Assert.Equal(published.ManagerId, draft.ManagerId);
        Assert.Equal(published.RestaurantId, draft.RestaurantId);
        Assert.Equal(published.Date, draft.Date);
        Assert.Equal(published.Start, draft.Start);
        Assert.Equal(published.End, draft.End);
    }

    [Fact]
    public void CopyOf_rejects_a_missing_shift()
    {
        Assert.Throws<ArgumentNullException>(() => DraftShift.CopyOf(null!));
    }

    [Fact]
    public void Reschedule_changes_the_date_and_times()
    {
        var draft = CreateDraft();

        draft.Reschedule(_wednesday, new TimeOnly(10, 0), new TimeOnly(18, 0));

        Assert.Equal(_wednesday, draft.Date);
        Assert.Equal(new TimeOnly(10, 0), draft.Start);
        Assert.Equal(new TimeOnly(18, 0), draft.End);
    }

    [Fact]
    public void Reschedule_keeps_the_source_and_the_manager()
    {
        var sourceShiftId = Guid.NewGuid();
        var draft = CreateDraft(sourceShiftId);

        draft.Reschedule(_wednesday, new TimeOnly(10, 0), new TimeOnly(18, 0));

        Assert.Equal(sourceShiftId, draft.SourceShiftId);
        Assert.Equal(_managerId, draft.ManagerId);
    }

    [Fact]
    public void Reschedule_rejects_an_end_before_the_start_and_keeps_the_old_times()
    {
        var draft = CreateDraft();

        var exception = Assert.Throws<ArgumentException>(
            () => draft.Reschedule(_wednesday, new TimeOnly(18, 0), new TimeOnly(10, 0)));

        Assert.Equal("end", exception.ParamName);
        Assert.Equal(_tuesday, draft.Date);
        Assert.Equal(new TimeOnly(9, 0), draft.Start);
        Assert.Equal(new TimeOnly(17, 0), draft.End);
    }

    private static DraftShift CreateDraft(Guid? sourceShiftId = null) =>
        new(sourceShiftId, _managerId, _restaurantId, _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0));
}
