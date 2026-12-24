using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Scheduling;

public class ScheduleChangesTests
{
    private static readonly Guid _restaurantId = Guid.NewGuid();
    private static readonly Guid _mayaId = Guid.NewGuid();
    private static readonly Guid _priyaId = Guid.NewGuid();
    private static readonly Guid _jordanId = Guid.NewGuid();
    private static readonly Guid _samId = Guid.NewGuid();
    private static readonly DateOnly _tuesday = new(2026, 12, 1);
    private static readonly DateOnly _wednesday = new(2026, 12, 2);

    private readonly Shift _maya = Published(_mayaId, _tuesday, 9, 0, 17, 0);
    private readonly Shift _priya = Published(_priyaId, _tuesday, 17, 0, 23, 50);
    private readonly Shift _jordan = Published(_jordanId, _wednesday, 14, 0, 22, 0);

    private IReadOnlyList<Shift> PublishedWeek => [_maya, _priya, _jordan];

    [Fact]
    public void An_untouched_copy_of_the_week_has_no_changes()
    {
        var draft = PublishedWeek.Select(DraftShift.CopyOf).ToList();

        var changes = ScheduleChanges.Between(PublishedWeek, draft);

        Assert.Empty(changes.Added);
        Assert.Empty(changes.Edited);
        Assert.Empty(changes.Removed);
        Assert.False(changes.HasChanges);
    }

    [Fact]
    public void Two_empty_weeks_have_no_changes()
    {
        var changes = ScheduleChanges.Between([], []);

        Assert.False(changes.HasChanges);
    }

    [Fact]
    public void A_new_draft_shift_is_added()
    {
        var sam = New(_samId, _wednesday, 7, 0, 15, 0);
        var draft = PublishedWeek.Select(DraftShift.CopyOf).Append(sam).ToList();

        var changes = ScheduleChanges.Between(PublishedWeek, draft);

        Assert.Equal(sam, Assert.Single(changes.Added));
        Assert.Empty(changes.Edited);
        Assert.Empty(changes.Removed);
        Assert.True(changes.HasChanges);
    }

    [Fact]
    public void A_published_shift_missing_from_the_draft_is_removed()
    {
        List<DraftShift> draft = [DraftShift.CopyOf(_maya), DraftShift.CopyOf(_priya)];

        var changes = ScheduleChanges.Between(PublishedWeek, draft);

        Assert.Equal(_jordan, Assert.Single(changes.Removed));
        Assert.Empty(changes.Added);
        Assert.Empty(changes.Edited);
    }

    [Fact]
    public void A_copy_with_new_times_is_edited()
    {
        var mayaCopy = DraftShift.CopyOf(_maya);
        mayaCopy.Reschedule(_tuesday, new TimeOnly(10, 0), new TimeOnly(18, 0));
        List<DraftShift> draft = [mayaCopy, DraftShift.CopyOf(_priya), DraftShift.CopyOf(_jordan)];

        var changes = ScheduleChanges.Between(PublishedWeek, draft);

        Assert.Equal(new ShiftEdit(_maya, mayaCopy), Assert.Single(changes.Edited));
        Assert.Empty(changes.Added);
        Assert.Empty(changes.Removed);
    }

    [Fact]
    public void A_copy_moved_to_another_day_is_edited()
    {
        var mayaCopy = DraftShift.CopyOf(_maya);
        mayaCopy.Reschedule(_wednesday, _maya.Start, _maya.End);
        List<DraftShift> draft = [mayaCopy, DraftShift.CopyOf(_priya), DraftShift.CopyOf(_jordan)];

        var changes = ScheduleChanges.Between(PublishedWeek, draft);

        Assert.Equal(new ShiftEdit(_maya, mayaCopy), Assert.Single(changes.Edited));
    }

    [Fact]
    public void A_copy_given_to_another_manager_is_edited()
    {
        var reassigned = new DraftShift(_maya.Id, _samId, _restaurantId, _maya.Date, _maya.Start, _maya.End);
        List<DraftShift> draft = [reassigned, DraftShift.CopyOf(_priya), DraftShift.CopyOf(_jordan)];

        var changes = ScheduleChanges.Between(PublishedWeek, draft);

        Assert.Equal(new ShiftEdit(_maya, reassigned), Assert.Single(changes.Edited));
    }

    [Fact]
    public void A_copy_rescheduled_and_then_set_back_is_not_a_change()
    {
        var mayaCopy = DraftShift.CopyOf(_maya);
        mayaCopy.Reschedule(_tuesday, new TimeOnly(10, 0), new TimeOnly(18, 0));
        mayaCopy.Reschedule(_maya.Date, _maya.Start, _maya.End);
        List<DraftShift> draft = [mayaCopy, DraftShift.CopyOf(_priya), DraftShift.CopyOf(_jordan)];

        var changes = ScheduleChanges.Between(PublishedWeek, draft);

        Assert.False(changes.HasChanges);
    }

    [Fact]
    public void Added_edited_and_removed_are_reported_together()
    {
        var sam = New(_samId, _wednesday, 7, 0, 15, 0);
        var mayaCopy = DraftShift.CopyOf(_maya);
        mayaCopy.Reschedule(_tuesday, new TimeOnly(10, 0), new TimeOnly(18, 0));
        List<DraftShift> draft = [mayaCopy, DraftShift.CopyOf(_priya), sam];

        var changes = ScheduleChanges.Between(PublishedWeek, draft);

        Assert.Equal(sam, Assert.Single(changes.Added));
        Assert.Equal(new ShiftEdit(_maya, mayaCopy), Assert.Single(changes.Edited));
        Assert.Equal(_jordan, Assert.Single(changes.Removed));
    }

    [Fact]
    public void An_empty_draft_removes_the_whole_week_in_date_and_time_order()
    {
        var changes = ScheduleChanges.Between([_jordan, _priya, _maya], []);

        Assert.Equal(new[] { _maya, _priya, _jordan }, changes.Removed);
        Assert.Empty(changes.Added);
    }

    [Fact]
    public void A_first_ever_week_adds_every_draft_shift_in_date_and_time_order()
    {
        var wednesdaySam = New(_samId, _wednesday, 7, 0, 15, 0);
        var tuesdayPriya = New(_priyaId, _tuesday, 17, 0, 23, 50);
        var tuesdayMaya = New(_mayaId, _tuesday, 9, 0, 17, 0);

        var changes = ScheduleChanges.Between([], [wednesdaySam, tuesdayPriya, tuesdayMaya]);

        Assert.Equal(new[] { tuesdayMaya, tuesdayPriya, wednesdaySam }, changes.Added);
        Assert.Empty(changes.Removed);
    }

    [Fact]
    public void A_draft_shift_whose_source_is_not_in_the_published_week_counts_as_added()
    {
        var orphan = new DraftShift(Guid.NewGuid(), _samId, _restaurantId, _wednesday, new TimeOnly(7, 0), new TimeOnly(15, 0));
        var draft = PublishedWeek.Select(DraftShift.CopyOf).Append(orphan).ToList();

        var changes = ScheduleChanges.Between(PublishedWeek, draft);

        Assert.Equal(orphan, Assert.Single(changes.Added));
        Assert.Empty(changes.Edited);
        Assert.Empty(changes.Removed);
    }

    private static Shift Published(Guid managerId, DateOnly date, int startHour, int startMinute, int endHour, int endMinute) =>
        new(managerId, _restaurantId, date, new TimeOnly(startHour, startMinute), new TimeOnly(endHour, endMinute));

    private static DraftShift New(Guid managerId, DateOnly date, int startHour, int startMinute, int endHour, int endMinute) =>
        new(null, managerId, _restaurantId, date, new TimeOnly(startHour, startMinute), new TimeOnly(endHour, endMinute));
}
