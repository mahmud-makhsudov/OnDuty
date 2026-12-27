using OnDuty.Domain.Duty;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Duty;

public class HandoverCalculatorTests
{
    private static readonly Guid _restaurantId = Guid.NewGuid();
    private static readonly DateOnly _tuesday = new(2026, 12, 1);
    private static readonly DateOnly _wednesday = new(2026, 12, 2);

    private readonly ManagerShift _maya = Create("Maya", Area.FrontOfHouse, 9, 17);
    private readonly ManagerShift _jordan = Create("Jordan", Area.FrontOfHouse, 16, 23);

    [Fact]
    public void There_is_no_handover_more_than_thirty_minutes_before_the_shift_ends()
    {
        var handover = HandoverCalculator.For(_maya, [_maya, _jordan], At(16, 29));

        Assert.Null(handover);
    }

    [Theory]
    [InlineData(16, 30)]
    [InlineData(16, 59)]
    [InlineData(17, 10)]
    public void The_handover_shows_from_thirty_minutes_before_the_end(int hour, int minute)
    {
        var handover = HandoverCalculator.For(_maya, [_maya, _jordan], At(hour, minute));

        Assert.Equal(_jordan, Assert.Single(handover!.TakingOver));
    }

    [Fact]
    public void Someone_who_starts_exactly_when_the_shift_ends_takes_over()
    {
        var alex = Create("Alex", Area.FrontOfHouse, 17, 23);

        var handover = HandoverCalculator.For(_maya, [_maya, alex], At(16, 45));

        Assert.Equal(alex, Assert.Single(handover!.TakingOver));
    }

    [Fact]
    public void Someone_who_leaves_at_the_same_time_does_not_take_over()
    {
        var alex = Create("Alex", Area.FrontOfHouse, 12, 17);

        var handover = HandoverCalculator.For(_maya, [_maya, alex], At(16, 45));

        Assert.NotNull(handover);
        Assert.Empty(handover.TakingOver);
    }

    [Fact]
    public void Someone_who_starts_later_does_not_take_over()
    {
        var alex = Create("Alex", Area.FrontOfHouse, 18, 23);

        var handover = HandoverCalculator.For(_maya, [_maya, alex], At(16, 45));

        Assert.NotNull(handover);
        Assert.Empty(handover.TakingOver);
    }

    [Fact]
    public void Someone_who_works_the_same_hours_on_another_day_does_not_take_over()
    {
        var jordanOnWednesday = ShiftFor(_jordan.Manager, _wednesday, 16, 23);

        var handover = HandoverCalculator.For(_maya, [_maya, jordanOnWednesday], At(16, 45));

        Assert.NotNull(handover);
        Assert.Empty(handover.TakingOver);
    }

    [Fact]
    public void Someone_from_the_other_area_does_not_take_over()
    {
        var priya = Create("Priya", Area.BackOfHouse, 16, 23);

        var handover = HandoverCalculator.For(_maya, [_maya, priya], At(16, 45));

        Assert.NotNull(handover);
        Assert.Empty(handover.TakingOver);
    }

    [Fact]
    public void An_inactive_manager_does_not_take_over()
    {
        _jordan.Manager.Deactivate();

        var handover = HandoverCalculator.For(_maya, [_maya, _jordan], At(16, 45));

        Assert.NotNull(handover);
        Assert.Empty(handover.TakingOver);
    }

    [Fact]
    public void Everyone_who_takes_over_is_listed_by_name()
    {
        var alex = Create("Alex", Area.FrontOfHouse, 17, 22);

        var handover = HandoverCalculator.For(_maya, [_maya, _jordan, alex], At(16, 45));

        Assert.Equal(new[] { alex, _jordan }, handover!.TakingOver);
    }

    [Fact]
    public void There_is_no_handover_when_the_manager_continues_with_another_shift()
    {
        var mayaEvening = ShiftFor(_maya.Manager, _tuesday, 17, 21);

        var handover = HandoverCalculator.For(_maya, [_maya, mayaEvening, _jordan], At(16, 45));

        Assert.Null(handover);
    }

    [Fact]
    public void A_shift_that_ends_just_after_midnight_has_a_handover()
    {
        var shortShift = new ManagerShift(_maya.Manager, new Shift(
            _maya.Manager.Id,
            _restaurantId,
            _tuesday,
            new TimeOnly(0, 0),
            new TimeOnly(0, 20)));

        var handover = HandoverCalculator.For(shortShift, [shortShift], At(0, 10));

        Assert.NotNull(handover);
    }

    private static DateTime At(int hour, int minute) => _tuesday.ToDateTime(new TimeOnly(hour, minute));

    private static ManagerShift Create(string name, Area area, int startHour, int endHour) =>
        ShiftFor(new Manager(_restaurantId, name, area), _tuesday, startHour, endHour);

    private static ManagerShift ShiftFor(Manager manager, DateOnly date, int startHour, int endHour) =>
        new(manager, new Shift(manager.Id, _restaurantId, date, new TimeOnly(startHour, 0), new TimeOnly(endHour, 0)));
}
