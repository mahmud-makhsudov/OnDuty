using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Scheduling;

public class ShiftOverlapsTests
{
    private static readonly Guid _restaurantId = Guid.NewGuid();
    private static readonly Guid _mayaId = Guid.NewGuid();
    private static readonly Guid _jordanId = Guid.NewGuid();
    private static readonly DateOnly _tuesday = new(2026, 12, 1);
    private static readonly DateOnly _wednesday = new(2026, 12, 2);

    [Fact]
    public void No_shifts_have_no_overlaps()
    {
        Assert.Empty(ShiftOverlaps.Find([]));
    }

    [Fact]
    public void Different_managers_at_the_same_time_do_not_overlap()
    {
        var maya = Draft(_mayaId, _tuesday, 9, 17);
        var jordan = Draft(_jordanId, _tuesday, 9, 17);

        Assert.Empty(ShiftOverlaps.Find([maya, jordan]));
    }

    [Fact]
    public void The_same_manager_on_different_days_does_not_overlap()
    {
        var tuesday = Draft(_mayaId, _tuesday, 9, 17);
        var wednesday = Draft(_mayaId, _wednesday, 9, 17);

        Assert.Empty(ShiftOverlaps.Find([tuesday, wednesday]));
    }

    [Fact]
    public void Shifts_that_only_touch_do_not_overlap()
    {
        var morning = Draft(_mayaId, _tuesday, 9, 13);
        var afternoon = Draft(_mayaId, _tuesday, 13, 17);

        Assert.Empty(ShiftOverlaps.Find([morning, afternoon]));
    }

    [Fact]
    public void Shifts_that_partly_overlap_are_reported()
    {
        var day = Draft(_mayaId, _tuesday, 9, 17);
        var evening = Draft(_mayaId, _tuesday, 15, 20);

        var overlap = Assert.Single(ShiftOverlaps.Find([day, evening]));

        Assert.Equal(new ShiftOverlap(day, evening), overlap);
    }

    [Fact]
    public void A_shift_inside_another_is_reported()
    {
        var day = Draft(_mayaId, _tuesday, 9, 17);
        var lunch = Draft(_mayaId, _tuesday, 11, 13);

        var overlap = Assert.Single(ShiftOverlaps.Find([day, lunch]));

        Assert.Equal(new ShiftOverlap(day, lunch), overlap);
    }

    [Fact]
    public void Two_shifts_at_exactly_the_same_time_are_reported()
    {
        var first = Draft(_mayaId, _tuesday, 9, 17);
        var second = Draft(_mayaId, _tuesday, 9, 17);

        var overlap = Assert.Single(ShiftOverlaps.Find([first, second]));

        Assert.Contains(first, new[] { overlap.First, overlap.Second });
        Assert.Contains(second, new[] { overlap.First, overlap.Second });
    }

    [Fact]
    public void The_earlier_shift_comes_first_whatever_the_input_order()
    {
        var day = Draft(_mayaId, _tuesday, 9, 17);
        var evening = Draft(_mayaId, _tuesday, 15, 20);

        var overlap = Assert.Single(ShiftOverlaps.Find([evening, day]));

        Assert.Equal(new ShiftOverlap(day, evening), overlap);
    }

    [Fact]
    public void Each_overlapping_pair_is_reported_once()
    {
        var a = Draft(_mayaId, _tuesday, 9, 12);
        var b = Draft(_mayaId, _tuesday, 11, 14);
        var c = Draft(_mayaId, _tuesday, 13, 16);

        var overlaps = ShiftOverlaps.Find([a, b, c]);

        Assert.Equal(new[] { new ShiftOverlap(a, b), new ShiftOverlap(b, c) }, overlaps);
    }

    [Fact]
    public void Overlaps_of_several_managers_are_ordered_by_date_then_start()
    {
        var jordanWednesday = Draft(_jordanId, _wednesday, 8, 12);
        var jordanWednesdayLate = Draft(_jordanId, _wednesday, 10, 14);
        var mayaTuesday = Draft(_mayaId, _tuesday, 14, 18);
        var mayaTuesdayLate = Draft(_mayaId, _tuesday, 16, 20);

        var overlaps = ShiftOverlaps.Find([jordanWednesdayLate, mayaTuesdayLate, jordanWednesday, mayaTuesday]);

        Assert.Equal(
            new[] { new ShiftOverlap(mayaTuesday, mayaTuesdayLate), new ShiftOverlap(jordanWednesday, jordanWednesdayLate) },
            overlaps);
    }

    private static DraftShift Draft(Guid managerId, DateOnly date, int startHour, int endHour) =>
        new(null, managerId, _restaurantId, date, new TimeOnly(startHour, 0), new TimeOnly(endHour, 0));
}
