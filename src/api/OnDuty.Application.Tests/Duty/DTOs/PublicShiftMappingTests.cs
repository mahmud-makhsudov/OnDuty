using OnDuty.Application.Duty.DTOs;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Application.Tests.Duty.DTOs;

public class PublicShiftMappingTests
{
    [Fact]
    public void ToPublicDto_copies_what_the_public_may_see()
    {
        var manager = new Manager(Guid.NewGuid(), "Maya Chen", Area.BackOfHouse, "+14165550101");
        var shift = new Shift(manager.Id, manager.RestaurantId, new DateOnly(2026, 12, 1), new TimeOnly(9, 0), new TimeOnly(17, 0));

        var dto = new ManagerShift(manager, shift).ToPublicDto();

        Assert.Equal("Maya Chen", dto.ManagerName);
        Assert.Equal(Area.BackOfHouse, dto.Area);
        Assert.Equal(new DateOnly(2026, 12, 1), dto.Date);
        Assert.Equal(new TimeOnly(9, 0), dto.Start);
        Assert.Equal(new TimeOnly(17, 0), dto.End);
    }

    [Fact]
    public void PublicShiftDto_holds_nothing_beyond_names_and_schedules()
    {
        var properties = typeof(PublicShiftDto).GetProperties().Select(property => property.Name);

        Assert.Equal(new[] { "ManagerName", "Area", "Date", "Start", "End" }, properties);
    }
}
