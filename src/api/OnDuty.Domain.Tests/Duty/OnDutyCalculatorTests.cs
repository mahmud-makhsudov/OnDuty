using OnDuty.Domain.Duty;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Duty;

public class OnDutyCalculatorTests
{
    private static readonly DateOnly _tuesday = new(2026, 12, 1);
    private static readonly DateOnly _wednesday = new(2026, 12, 2);

    private readonly Restaurant _restaurant = new("Main Street", "main-street");
    private readonly ManagerShift _maya;
    private readonly ManagerShift _priya;
    private readonly ManagerShift _jordan;

    public OnDutyCalculatorTests()
    {
        _restaurant.SetBuffers(15, 15);

        _maya = Create("Maya", Area.FrontOfHouse, _tuesday, 9, 0, 17, 0);
        _priya = Create("Priya", Area.FrontOfHouse, _tuesday, 17, 0, 23, 50);
        _jordan = Create("Jordan", Area.BackOfHouse, _tuesday, 14, 0, 22, 0);
    }

    private IReadOnlyList<ManagerShift> Shifts => [_maya, _priya, _jordan];

    [Fact]
    public void CurrentlyOnDuty_is_empty_without_shifts()
    {
        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, [], At(_tuesday, 12, 0));

        Assert.Empty(onDuty);
    }

    [Fact]
    public void CurrentlyOnDuty_includes_a_manager_during_their_shift()
    {
        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_tuesday, 12, 0));

        Assert.Equal(_maya, Assert.Single(onDuty));
    }

    [Fact]
    public void CurrentlyOnDuty_excludes_a_manager_before_the_buffer_starts()
    {
        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_tuesday, 8, 44));

        Assert.Empty(onDuty);
    }

    [Fact]
    public void CurrentlyOnDuty_includes_a_manager_from_the_first_minute_of_the_buffer()
    {
        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_tuesday, 8, 45));

        Assert.Equal(_maya, Assert.Single(onDuty));
    }

    [Fact]
    public void CurrentlyOnDuty_includes_a_manager_until_just_before_the_buffer_ends()
    {
        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_tuesday, 17, 14));

        Assert.Contains(_maya, onDuty);
    }

    [Fact]
    public void CurrentlyOnDuty_excludes_a_manager_once_the_buffer_has_ended()
    {
        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_tuesday, 17, 15));

        Assert.DoesNotContain(_maya, onDuty);
    }

    [Fact]
    public void CurrentlyOnDuty_is_ordered_by_area_then_by_start()
    {
        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_tuesday, 16, 50));

        Assert.Equal(new[] { _maya, _priya, _jordan }, onDuty);
    }

    [Fact]
    public void CurrentlyOnDuty_includes_a_buffer_that_runs_past_midnight()
    {
        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_wednesday, 0, 4));

        Assert.Equal(_priya, Assert.Single(onDuty));
    }

    [Fact]
    public void CurrentlyOnDuty_includes_a_buffer_that_starts_before_midnight()
    {
        var sam = Create("Sam", Area.BackOfHouse, _wednesday, 0, 10, 6, 0);

        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, [.. Shifts, sam], At(_tuesday, 23, 56));

        Assert.Contains(sam, onDuty);
    }

    [Fact]
    public void CurrentlyOnDuty_ignores_inactive_managers()
    {
        _maya.Manager.Deactivate();

        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_tuesday, 12, 0));

        Assert.Empty(onDuty);
    }

    [Fact]
    public void CurrentlyOnDuty_ignores_shifts_on_other_days()
    {
        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_wednesday, 12, 0));

        Assert.Empty(onDuty);
    }

    [Fact]
    public void CurrentlyOnDuty_uses_the_exact_shift_times_when_buffers_are_zero()
    {
        _restaurant.SetBuffers(0, 0);

        Assert.Empty(OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_tuesday, 8, 59)));
        Assert.DoesNotContain(_maya, OnDutyCalculator.CurrentlyOnDuty(_restaurant, Shifts, At(_tuesday, 17, 0)));
    }

    [Fact]
    public void CurrentlyOnDuty_ignores_shifts_of_another_restaurant()
    {
        var otherRestaurant = new Restaurant("Granville", "granville");
        var kim = ShiftFor(new Manager(otherRestaurant.Id, "Kim", Area.FrontOfHouse), _tuesday, 9, 0, 17, 0);

        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, [.. Shifts, kim], At(_tuesday, 12, 0));

        Assert.Equal(_maya, Assert.Single(onDuty));
    }

    [Fact]
    public void CurrentlyOnDuty_lists_a_manager_once_when_buffers_make_two_of_their_shifts_overlap()
    {
        var morning = ShiftFor(_maya.Manager, _tuesday, 9, 0, 13, 0);
        var afternoon = ShiftFor(_maya.Manager, _tuesday, 13, 0, 17, 0);

        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, [morning, afternoon], At(_tuesday, 13, 0));

        Assert.Equal(afternoon, Assert.Single(onDuty));
    }

    [Fact]
    public void CurrentlyOnDuty_keeps_the_shift_that_ends_last_across_midnight()
    {
        var priyaOvernight = ShiftFor(_priya.Manager, _wednesday, 0, 10, 6, 0);

        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, [.. Shifts, priyaOvernight], At(_tuesday, 23, 58));

        Assert.Equal(priyaOvernight, Assert.Single(onDuty));
    }

    [Fact]
    public void CurrentlyOnDuty_orders_by_window_start_across_midnight()
    {
        var alex = Create("Alex", Area.FrontOfHouse, _wednesday, 0, 10, 6, 0);

        var onDuty = OnDutyCalculator.CurrentlyOnDuty(_restaurant, [.. Shifts, alex], At(_tuesday, 23, 58));

        Assert.Equal(new[] { _priya, alex }, onDuty);
    }

    [Fact]
    public void NextUp_is_the_first_upcoming_shift_in_each_area()
    {
        var next = OnDutyCalculator.NextUp(_restaurant, Shifts, At(_tuesday, 7, 0));

        Assert.Equal(new[] { _maya, _jordan }, next);
    }

    [Fact]
    public void NextUp_skips_shifts_that_have_already_started()
    {
        var next = OnDutyCalculator.NextUp(_restaurant, Shifts, At(_tuesday, 12, 0));

        Assert.Equal(new[] { _priya, _jordan }, next);
    }

    [Fact]
    public void NextUp_is_empty_when_nothing_is_coming()
    {
        var next = OnDutyCalculator.NextUp(_restaurant, Shifts, At(_wednesday, 1, 0));

        Assert.Empty(next);
    }

    [Fact]
    public void NextUp_ignores_inactive_managers()
    {
        _maya.Manager.Deactivate();

        var next = OnDutyCalculator.NextUp(_restaurant, Shifts, At(_tuesday, 7, 0));

        Assert.Equal(new[] { _priya, _jordan }, next);
    }

    [Fact]
    public void NextUp_includes_everyone_who_starts_at_the_same_time_ordered_by_name()
    {
        var alex = Create("Alex", Area.FrontOfHouse, _tuesday, 9, 0, 13, 0);

        var next = OnDutyCalculator.NextUp(_restaurant, [.. Shifts, alex], At(_tuesday, 7, 0));

        Assert.Equal(new[] { alex, _maya, _jordan }, next);
    }

    [Fact]
    public void NextUp_skips_a_manager_who_is_already_on_duty()
    {
        var mayaMorning = ShiftFor(_maya.Manager, _tuesday, 9, 0, 12, 0);
        var mayaAfternoon = ShiftFor(_maya.Manager, _tuesday, 14, 0, 17, 0);

        var next = OnDutyCalculator.NextUp(_restaurant, [mayaMorning, mayaAfternoon, _priya, _jordan], At(_tuesday, 10, 0));

        Assert.Equal(new[] { _priya, _jordan }, next);
    }

    private static DateTime At(DateOnly date, int hour, int minute) => date.ToDateTime(new TimeOnly(hour, minute));

    private ManagerShift Create(string name, Area area, DateOnly date, int startHour, int startMinute, int endHour, int endMinute) =>
        ShiftFor(new Manager(_restaurant.Id, name, area), date, startHour, startMinute, endHour, endMinute);

    private static ManagerShift ShiftFor(Manager manager, DateOnly date, int startHour, int startMinute, int endHour, int endMinute) =>
        new(manager, new Shift(
            manager.Id,
            manager.RestaurantId,
            date,
            new TimeOnly(startHour, startMinute),
            new TimeOnly(endHour, endMinute)));
}
