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
}
