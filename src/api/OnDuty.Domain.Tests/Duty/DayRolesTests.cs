using OnDuty.Domain.Duty;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Duty;

public class DayRolesTests
{
    private static readonly Restaurant _restaurant = new("Main Street", "main-street");
    private static readonly DateOnly _tuesday = new(2026, 12, 1);
    private static readonly DateOnly _wednesday = new(2026, 12, 2);

    private readonly ManagerShift _maya = Create("Maya", Area.FrontOfHouse, 9, 0, 17, 0);
    private readonly ManagerShift _priya = Create("Priya", Area.FrontOfHouse, 17, 0, 23, 50);
    private readonly ManagerShift _sam = Create("Sam", Area.BackOfHouse, 7, 0, 15, 0);
    private readonly ManagerShift _jordan = Create("Jordan", Area.BackOfHouse, 14, 0, 22, 0);

    private IReadOnlyList<ManagerShift> DayShifts => [_maya, _priya, _sam, _jordan];

    [Fact]
    public void Returns_nothing_for_a_date_without_shifts()
    {
        var roles = DayRoles.For(_restaurant, DayShifts, _wednesday);

        Assert.Empty(roles);
    }

    [Fact]
    public void Returns_front_of_house_first_then_back_of_house()
    {
        var roles = DayRoles.For(_restaurant, DayShifts, _tuesday);

        Assert.Equal(new[] { Area.FrontOfHouse, Area.BackOfHouse }, roles.Select(x => x.Area));
    }

    [Fact]
    public void Openers_are_the_earliest_start_in_each_area()
    {
        var roles = DayRoles.For(_restaurant, DayShifts, _tuesday);

        Assert.Equal(_maya, Assert.Single(FrontOfHouse(roles).Openers));
        Assert.Equal(_sam, Assert.Single(BackOfHouse(roles).Openers));
    }

    [Fact]
    public void Closers_are_the_latest_end_in_each_area()
    {
        var roles = DayRoles.For(_restaurant, DayShifts, _tuesday);

        Assert.Equal(_priya, Assert.Single(FrontOfHouse(roles).Closers));
        Assert.Equal(_jordan, Assert.Single(BackOfHouse(roles).Closers));
    }

    [Fact]
    public void Shifts_starting_at_the_same_time_are_all_openers_ordered_by_name()
    {
        var alex = Create("Alex", Area.FrontOfHouse, 9, 0, 13, 0);

        var roles = DayRoles.For(_restaurant, [.. DayShifts, alex], _tuesday);

        Assert.Equal(new[] { alex, _maya }, FrontOfHouse(roles).Openers);
    }

    [Fact]
    public void Shifts_ending_at_the_same_time_are_all_closers_ordered_by_name()
    {
        var alex = Create("Alex", Area.FrontOfHouse, 15, 0, 23, 50);

        var roles = DayRoles.For(_restaurant, [.. DayShifts, alex], _tuesday);

        Assert.Equal(new[] { alex, _priya }, FrontOfHouse(roles).Closers);
    }

    [Fact]
    public void Shifts_on_other_dates_are_ignored()
    {
        var mayaOnWednesday = ShiftFor(_maya.Manager, _wednesday, 6, 0, 12, 0);

        var roles = DayRoles.For(_restaurant, [.. DayShifts, mayaOnWednesday], _tuesday);

        Assert.Equal(_maya, Assert.Single(FrontOfHouse(roles).Openers));
    }

    [Fact]
    public void Shifts_of_another_restaurant_are_ignored()
    {
        var otherRestaurant = new Restaurant("Granville", "granville");
        var kim = ShiftFor(new Manager(otherRestaurant.Id, "Kim", Area.FrontOfHouse), _tuesday, 6, 0, 12, 0);

        var roles = DayRoles.For(_restaurant, [.. DayShifts, kim], _tuesday);

        Assert.Equal(_maya, Assert.Single(FrontOfHouse(roles).Openers));
    }

    [Fact]
    public void A_manager_alone_in_an_area_is_both_opener_and_closer()
    {
        var roles = DayRoles.For(_restaurant, [_maya, _priya, _sam], _tuesday);

        var back = BackOfHouse(roles);
        Assert.Equal(_sam, Assert.Single(back.Openers));
        Assert.Equal(_sam, Assert.Single(back.Closers));
    }

    [Fact]
    public void Shifts_of_inactive_managers_are_ignored()
    {
        _maya.Manager.Deactivate();

        var roles = DayRoles.For(_restaurant, DayShifts, _tuesday);

        Assert.Equal(_priya, Assert.Single(FrontOfHouse(roles).Openers));
    }

    private static AreaRoles FrontOfHouse(IReadOnlyList<AreaRoles> roles) =>
        Assert.Single(roles, x => x.Area == Area.FrontOfHouse);

    private static AreaRoles BackOfHouse(IReadOnlyList<AreaRoles> roles) =>
        Assert.Single(roles, x => x.Area == Area.BackOfHouse);

    private static ManagerShift Create(string name, Area area, int startHour, int startMinute, int endHour, int endMinute) =>
        ShiftFor(new Manager(_restaurant.Id, name, area), _tuesday, startHour, startMinute, endHour, endMinute);

    private static ManagerShift ShiftFor(Manager manager, DateOnly date, int startHour, int startMinute, int endHour, int endMinute) =>
        new(manager, new Shift(
            manager.Id,
            manager.RestaurantId,
            date,
            new TimeOnly(startHour, startMinute),
            new TimeOnly(endHour, endMinute)));
}
