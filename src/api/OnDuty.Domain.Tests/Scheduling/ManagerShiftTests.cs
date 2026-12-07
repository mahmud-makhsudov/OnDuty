using OnDuty.Domain.Managers;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Tests.Scheduling;

public class ManagerShiftTests
{
    private static readonly Guid _restaurantId = Guid.NewGuid();
    private static readonly DateOnly _date = new(2026, 12, 1);

    [Fact]
    public void Constructor_pairs_a_manager_with_their_shift()
    {
        var manager = CreateManager();
        var shift = CreateShift(manager.Id, _restaurantId);

        var managerShift = new ManagerShift(manager, shift);

        Assert.Same(manager, managerShift.Manager);
        Assert.Same(shift, managerShift.Shift);
    }

    [Fact]
    public void Constructor_rejects_a_shift_of_another_manager()
    {
        var shift = CreateShift(Guid.NewGuid(), _restaurantId);

        var exception = Assert.Throws<ArgumentException>(() => new ManagerShift(CreateManager(), shift));

        Assert.Equal("shift", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_a_shift_at_another_restaurant()
    {
        var manager = CreateManager();
        var shift = CreateShift(manager.Id, Guid.NewGuid());

        var exception = Assert.Throws<ArgumentException>(() => new ManagerShift(manager, shift));

        Assert.Equal("shift", exception.ParamName);
    }

    private static Manager CreateManager() => new(_restaurantId, "Maya Chen", Area.FrontOfHouse);

    private static Shift CreateShift(Guid managerId, Guid restaurantId) =>
        new(managerId, restaurantId, _date, new TimeOnly(9, 0), new TimeOnly(17, 0));
}
